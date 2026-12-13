import { readFileSync } from 'node:fs';
import { join } from 'node:path';

const globalStyles = readFileSync(join(process.cwd(), 'src/styles.css'), 'utf8');

/**
 * Pruebas de los tokens de diseño (UX-DR1, UX-DR2, UX-DR3, UX-DR16).
 * Leen src/styles.css como fuente única y verifican contraste WCAG 2.1 AA,
 * escala tipográfica, espaciado y que no haya valores sueltos fuera de los tokens.
 */

type Mode = 'light' | 'dark';

const LIGHT_BLOCK = /:root\s*\{([^}]*)\}/;
const DARK_BLOCK = /@media \(prefers-color-scheme: dark\)\s*\{\s*:root\s*\{([^}]*)\}\s*\}/;

function stripComments(css: string): string {
  return css.replace(/\/\*[\s\S]*?\*\//g, '');
}

function parseDeclarations(block: string): Record<string, string> {
  const result: Record<string, string> = {};
  for (const match of block.matchAll(/--([a-z0-9-]+)\s*:\s*([^;]+);/g)) {
    result[match[1]] = match[2].trim();
  }
  return result;
}

function parseTokens(css: string): Record<Mode, Record<string, string>> {
  const source = stripComments(css);
  const light = parseDeclarations(LIGHT_BLOCK.exec(source)?.[1] ?? '');
  const dark = parseDeclarations(DARK_BLOCK.exec(source)?.[1] ?? '');
  return { light, dark: { ...light, ...dark } };
}

function resolve(tokens: Record<string, string>, name: string): string {
  const value = tokens[name];
  if (value === undefined) {
    throw new Error(`Token no definido: --${name}`);
  }
  const ref = /^var\(--([a-z0-9-]+)\)$/.exec(value);
  return ref ? resolve(tokens, ref[1]) : value;
}

function luminance(hex: string): number {
  const channels = [1, 3, 5].map((i) => parseInt(hex.slice(i, i + 2), 16) / 255);
  const [r, g, b] = channels.map((c) =>
    c <= 0.03928 ? c / 12.92 : Math.pow((c + 0.055) / 1.055, 2.4),
  );
  return 0.2126 * r + 0.7152 * g + 0.0722 * b;
}

function contrast(foreground: string, background: string): number {
  const a = luminance(foreground);
  const b = luminance(background);
  return (Math.max(a, b) + 0.05) / (Math.min(a, b) + 0.05);
}

const TEXT_MIN = 4.5;
const COMPONENT_MIN = 3;

interface Pair {
  name: string;
  fg: string;
  bg: string;
  min: number;
}

const PAIRS: Pair[] = [
  ...['surface-base', 'surface-raised'].flatMap((bg) => [
    { name: `ink-primary sobre ${bg}`, fg: 'ink-primary', bg, min: TEXT_MIN },
    { name: `ink-secondary sobre ${bg}`, fg: 'ink-secondary', bg, min: TEXT_MIN },
    { name: `ink-disabled sobre ${bg}`, fg: 'ink-disabled', bg, min: TEXT_MIN },
    { name: `primary sobre ${bg}`, fg: 'primary', bg, min: TEXT_MIN },
    { name: `status-pending sobre ${bg}`, fg: 'status-pending', bg, min: TEXT_MIN },
    { name: `status-done sobre ${bg}`, fg: 'status-done', bg, min: TEXT_MIN },
    { name: `status-attention sobre ${bg}`, fg: 'status-attention', bg, min: TEXT_MIN },
    { name: `border-hairline sobre ${bg}`, fg: 'border-hairline', bg, min: COMPONENT_MIN },
  ]),
  { name: 'primary-on sobre primary', fg: 'primary-on', bg: 'primary', min: TEXT_MIN },
];

/**
 * Pares que hoy NO cumplen y que DESIGN.md no resuelve. Cada uno queda como
 * pendiente explícito: la prueba exige que siga fallando (así no se olvida) y
 * que se retire de esta lista en cuanto se corrija el token.
 */
const KNOWN_GAPS: Record<string, string> = {
  'light|ink-disabled|surface-base': 'Texto deshabilitado 2.8:1 (DESIGN.md no define excepción).',
  'light|ink-disabled|surface-raised': 'Texto deshabilitado 3.0:1 (DESIGN.md no define excepción).',
  'light|border-hairline|surface-base': 'Borde hairline 1.25:1, menos de 3:1 de componente.',
  'light|border-hairline|surface-raised': 'Borde hairline 1.32:1, menos de 3:1 de componente.',
  'dark|status-attention|surface-base': 'DESIGN.md no define status-attention en oscuro; hereda el claro (2.4:1).',
  'dark|status-attention|surface-raised': 'DESIGN.md no define status-attention en oscuro; hereda el claro (2.1:1).',
  'dark|primary-on|primary': 'DESIGN.md no define primary-on en oscuro; blanco sobre primary-dark 2.35:1.',
};

const tokens = parseTokens(globalStyles);

describe('tokens de diseño: contraste WCAG 2.1 AA', () => {
  for (const mode of ['light', 'dark'] as Mode[]) {
    for (const pair of PAIRS) {
      const key = `${mode}|${pair.fg}|${pair.bg}`;
      it(`${mode}: ${pair.name} cumple ${pair.min}:1`, () => {
        const ratio = contrast(
          resolve(tokens[mode], `color-${pair.fg}`),
          resolve(tokens[mode], `color-${pair.bg}`),
        );
        if (key in KNOWN_GAPS) {
          expect(ratio, `${KNOWN_GAPS[key]} Si ya se corrigió, quitar de KNOWN_GAPS.`).toBeLessThan(pair.min);
        } else {
          expect(ratio).toBeGreaterThanOrEqual(pair.min);
        }
      });
    }
  }
});

describe('tokens de diseño: tipografía', () => {
  it('cuerpo 18 px, título 24 px y valor 40 px', () => {
    expect(resolve(tokens.light, 'font-size-body')).toBe('18px');
    expect(resolve(tokens.light, 'font-size-title')).toBe('24px');
    expect(resolve(tokens.light, 'font-size-value')).toBe('40px');
  });

  it('fuente del sistema', () => {
    expect(resolve(tokens.light, 'font-family-system')).toContain('system-ui');
  });
});

describe('tokens de diseño: espaciado', () => {
  it('solo usa la escala 4, 8, 12, 16, 24 y 32 px', () => {
    const values = [1, 2, 3, 4, 5, 6].map((i) => resolve(tokens.light, `space-${i}`));
    expect(values).toEqual(['4px', '8px', '12px', '16px', '24px', '32px']);
  });

  it('margen lateral del cuerpo en móvil es 16 px', () => {
    expect(resolve(tokens.light, 'space-4')).toBe('16px');
    expect(globalStyles).toMatch(/body\s*\{[^}]*padding-inline:\s*var\(--space-4\)/);
  });
});

describe('tokens de diseño: sin valores sueltos', () => {
  it('fuera de los tokens no hay colores literales', () => {
    const outside = stripComments(globalStyles)
      .replace(LIGHT_BLOCK, '')
      .replace(DARK_BLOCK, '');
    expect(outside).not.toMatch(/#[0-9a-f]{3,8}\b|rgba?\(|hsla?\(|oklch\(/i);
  });

  it('el modo oscuro sigue la preferencia del sistema', () => {
    expect(globalStyles).toMatch(/@media \(prefers-color-scheme: dark\)/);
    expect(globalStyles).not.toMatch(/localStorage|sessionStorage/);
  });
});
