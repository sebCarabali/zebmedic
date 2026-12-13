
# SessionState

Estado de la sesión. No incluye datos personales ni de salud.

## Properties

Name | Type
------------ | -------------
`authenticated` | boolean
`userId` | string

## Example

```typescript
import type { SessionState } from ''

// TODO: Update the object below with actual values
const example = {
  "authenticated": false,
  "userId": 0190a5c2-7d1e-7b3a-9f00-1c2d3e4f5a6b,
} satisfies SessionState

console.log(example)

// Convert the instance to a JSON string
const exampleJSON: string = JSON.stringify(example)
console.log(exampleJSON)

// Parse the JSON string back to an object
const exampleParsed = JSON.parse(exampleJSON) as SessionState
console.log(exampleParsed)
```

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


