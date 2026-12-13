# SesionApi

All URIs are relative to *http://localhost:3000*

| Method | HTTP request | Description |
|------------- | ------------- | -------------|
| [**getSession**](SesionApi.md#getsession) | **GET** /auth/session | Estado de la sesión del navegador |
| [**logout**](SesionApi.md#logout) | **POST** /auth/logout | Cierra la sesión del navegador |



## getSession

> SessionState getSession()

Estado de la sesión del navegador

Indica si la cookie de sesión corresponde a una sesión válida. Sin cookie o con una cookie caducada responde 200 con &#x60;authenticated: false&#x60;; no responde 401 para que la PWA pueda decidir si muestra el inicio de sesión sin tratarlo como error.

### Example

```ts
import {
  Configuration,
  SesionApi,
} from '';
import type { GetSessionRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new SesionApi();

  try {
    const data = await api.getSession();
    console.log(data);
  } catch (error) {
    console.error(error);
  }
}

// Run the test
example().catch(console.error);
```

### Parameters

This endpoint does not need any parameter.

### Return type

[**SessionState**](SessionState.md)

### Authorization

No authorization required

### HTTP request headers

- **Content-Type**: Not defined
- **Accept**: `application/json`


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Estado de la sesión. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)


## logout

> logout()

Cierra la sesión del navegador

Revoca la sesión en el BFF y en la API, y expira la cookie. Es idempotente: sin sesión activa también responde 204. La PWA debe vaciar su almacén local antes de llamar a este endpoint o advertir al usuario si no hay conexión (AD-7).

### Example

```ts
import {
  Configuration,
  SesionApi,
} from '';
import type { LogoutRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new SesionApi();

  try {
    const data = await api.logout();
    console.log(data);
  } catch (error) {
    console.error(error);
  }
}

// Run the test
example().catch(console.error);
```

### Parameters

This endpoint does not need any parameter.

### Return type

`void` (Empty response body)

### Authorization

No authorization required

### HTTP request headers

- **Content-Type**: Not defined
- **Accept**: Not defined


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **204** | Sesion cerrada. La cookie queda expirada. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)

