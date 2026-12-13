
# CredentialsRequest

Email y contraseña. Solo viajan del navegador al BFF y del BFF a la API, por HTTPS.

## Properties

Name | Type
------------ | -------------
`email` | string
`contrasena` | string

## Example

```typescript
import type { CredentialsRequest } from ''

// TODO: Update the object below with actual values
const example = {
  "email": persona@ejemplo.test,
  "contrasena": clave-de-ejemplo-1,
} satisfies CredentialsRequest

console.log(example)

// Convert the instance to a JSON string
const exampleJSON: string = JSON.stringify(example)
console.log(exampleJSON)

// Parse the JSON string back to an object
const exampleParsed = JSON.parse(exampleJSON) as CredentialsRequest
console.log(exampleParsed)
```

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


