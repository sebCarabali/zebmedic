# SesionApi

All URIs are relative to *http://localhost:3000*

| Method | HTTP request | Description |
|------------- | ------------- | -------------|
| [**getSession**](SesionApi.md#getsession) | **GET** /auth/session | Estado de la sesión del navegador |
| [**loginWithPassword**](SesionApi.md#loginwithpassword) | **POST** /auth/login | Inicia sesión con email y contraseña |
| [**logout**](SesionApi.md#logout) | **POST** /auth/logout | Cierra la sesión del navegador |
| [**registerAccount**](SesionApi.md#registeraccount) | **POST** /auth/register | Crea una cuenta con email y contraseña |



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


## loginWithPassword

> SessionState loginWithPassword(credentialsRequest)

Inicia sesión con email y contraseña

Verifica las credenciales en la API. Con credenciales correctas responde con la misma cookie de sesión que el inicio con Google. Un email o una contraseña incorrectos responden 401 con un mensaje genérico. Cinco intentos fallidos seguidos bloquean la cuenta 15 minutos [ASSUMPTION]: responde 429 con Retry-After en segundos.

### Example

```ts
import {
  Configuration,
  SesionApi,
} from '';
import type { LoginWithPasswordRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new SesionApi();

  const body = {
    // CredentialsRequest
    credentialsRequest: ...,
  } satisfies LoginWithPasswordRequest;

  try {
    const data = await api.loginWithPassword(body);
    console.log(data);
  } catch (error) {
    console.error(error);
  }
}

// Run the test
example().catch(console.error);
```

### Parameters


| Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **credentialsRequest** | [CredentialsRequest](CredentialsRequest.md) |  | |

### Return type

[**SessionState**](SessionState.md)

### Authorization

No authorization required

### HTTP request headers

- **Content-Type**: `application/json`
- **Accept**: `application/json`


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | Sesión iniciada. Incluye la cookie &#x60;zm_sesion&#x60; (HttpOnly; Secure; SameSite&#x3D;Strict). |  * Set-Cookie - Cookie de sesión del navegador. El valor es opaco y no es un token. <br>  |
| **400** | Error con mensaje en español para la persona usuaria. No contiene datos de salud. |  -  |
| **401** | Error con mensaje en español para la persona usuaria. No contiene datos de salud. |  -  |
| **429** | Cuenta bloqueada temporalmente. |  * Retry-After - Segundos hasta que se puede volver a intentar. <br>  |
| **503** | Error con mensaje en español para la persona usuaria. No contiene datos de salud. |  -  |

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


## registerAccount

> SessionState registerAccount(credentialsRequest)

Crea una cuenta con email y contraseña

Crea la cuenta en la API y deja la sesión iniciada. El BFF guarda el token en el servidor y responde con la cookie de sesión. Un email ya registrado responde 409 con un mensaje que invita a iniciar sesión.

### Example

```ts
import {
  Configuration,
  SesionApi,
} from '';
import type { RegisterAccountRequest } from '';

async function example() {
  console.log("🚀 Testing  SDK...");
  const api = new SesionApi();

  const body = {
    // CredentialsRequest
    credentialsRequest: ...,
  } satisfies RegisterAccountRequest;

  try {
    const data = await api.registerAccount(body);
    console.log(data);
  } catch (error) {
    console.error(error);
  }
}

// Run the test
example().catch(console.error);
```

### Parameters


| Name | Type | Description  | Notes |
|------------- | ------------- | ------------- | -------------|
| **credentialsRequest** | [CredentialsRequest](CredentialsRequest.md) |  | |

### Return type

[**SessionState**](SessionState.md)

### Authorization

No authorization required

### HTTP request headers

- **Content-Type**: `application/json`
- **Accept**: `application/json`


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Cuenta creada y sesión iniciada. Incluye la cookie &#x60;zm_sesion&#x60; (HttpOnly; Secure; SameSite&#x3D;Strict). |  * Set-Cookie - Cookie de sesión del navegador. El valor es opaco y no es un token. <br>  |
| **400** | Error con mensaje en español para la persona usuaria. No contiene datos de salud. |  -  |
| **409** | Error con mensaje en español para la persona usuaria. No contiene datos de salud. |  -  |
| **503** | Error con mensaje en español para la persona usuaria. No contiene datos de salud. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#api-endpoints) [[Back to Model list]](../README.md#models) [[Back to README]](../README.md)

