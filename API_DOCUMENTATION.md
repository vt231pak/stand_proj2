# Volonteen API Documentation

**Version:** 1.0.0  
**Last Updated:** May 22, 2026  
**Base URL:** `http://localhost:5000` (Development) | `https://api.volonteen.com` (Production)

---

## Table of Contents

1. [Authentication](#authentication)
2. [API Endpoints](#api-endpoints)
3. [Request/Response Examples](#requestresponse-examples)
4. [Status Codes](#status-codes)
5. [Error Handling](#error-handling)
6. [Rate Limiting](#rate-limiting)
7. [Best Practices](#best-practices)

---

## Authentication

### Overview

The Volonteen API uses **JWT (JSON Web Token)** Bearer authentication. All endpoints except the login endpoint require a valid JWT token.

### Getting a Token

1. Call the `/api/auth/login` endpoint with username/email and password
2. Receive JWT token and expiration time
3. Include token in `Authorization` header for subsequent requests

### Token Format

```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Token Details

- **Type:** JWT (HS256 algorithm)
- **Duration:** 3 hours from issuance
- **Claims:** 
  - `sub` - User ID
  - `unique_name` - Username/Email
  - `jti` - Token ID (for tracking)

### Token Refresh

Currently, tokens do not refresh automatically. Users must re-authenticate after 3 hours by calling the login endpoint again.

---

## API Endpoints

### 1. Authentication Endpoints

#### 1.1 User Login

**Endpoint:** `POST /api/auth/login`

**Description:** Authenticates a user and returns a JWT token.

**Authentication Required:** No

**Request Headers:**
```
Content-Type: application/json
Accept: application/json
```

**Request Body:**
```json
{
  "userName": "john.doe@example.com",
  "password": "SecurePass123"
}
```

**Request Parameters:**

| Parameter | Type | Required | Description |
|-----------|------|----------|-------------|
| userName | string | Yes | User email or username |
| password | string | Yes | User password (minimum 8 characters) |

**Success Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIn0...",
  "expiration": "2026-05-22T22:00:00Z"
}
```

**Error Responses:**

- **400 Bad Request** - Missing or invalid credentials
  ```json
  {
    "error": "Username and password must be provided."
  }
  ```

- **401 Unauthorized** - Invalid credentials
  ```json
  {
    "error": "Invalid username or password"
  }
  ```

**Usage Example (cURL):**
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "userName": "john.doe@example.com",
    "password": "SecurePass123"
  }'
```

**Usage Example (JavaScript):**
```javascript
const response = await fetch('http://localhost:5000/api/auth/login', {
  method: 'POST',
  headers: {
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    userName: 'john.doe@example.com',
    password: 'SecurePass123'
  })
});

const data = await response.json();
localStorage.setItem('jwt_token', data.token);
```

**Usage Example (Python):**
```python
import requests

response = requests.post('http://localhost:5000/api/auth/login', json={
    'userName': 'john.doe@example.com',
    'password': 'SecurePass123'
})

data = response.json()
token = data['token']
```

---

### 2. Event Endpoints

#### 2.1 Get All Events

**Endpoint:** `GET /api/events`

**Description:** Retrieves a paginated list of all volunteer events.

**Authentication Required:** Yes (JWT Token)

**Request Headers:**
```
Authorization: Bearer {token}
Accept: application/json
```

**Query Parameters:**

| Parameter | Type | Required | Default | Description |
|-----------|------|----------|---------|-------------|
| page | integer | No | 1 | Page number (minimum 1) |
| pageSize | integer | No | 20 | Items per page (1-100) |
| status | string | No | - | Filter by status: scheduled, ongoing, completed, cancelled |

**Success Response (200 OK):**
```json
{
  "count": 2,
  "page": 1,
  "totalPages": 5,
  "events": [
    {
      "eventID": 1,
      "title": "Community Garden Cleanup",
      "description": "Help us clean and maintain the community garden in downtown area",
      "location": "123 Main Street, Downtown",
      "eventDate": "2026-05-25T09:00:00Z",
      "createdDate": "2026-05-20T10:30:00Z",
      "status": "scheduled",
      "participantCount": 12,
      "capacity": 50
    },
    {
      "eventID": 2,
      "title": "Local Food Bank Sorting",
      "description": "Assist in sorting and organizing donations at our local food bank",
      "location": "456 Oak Avenue, Warehouse District",
      "eventDate": "2026-05-28T14:00:00Z",
      "createdDate": "2026-05-18T15:45:00Z",
      "status": "scheduled",
      "participantCount": 8,
      "capacity": 30
    }
  ]
}
```

**Response Fields:**

| Field | Type | Description |
|-------|------|-------------|
| count | integer | Number of events in this response |
| page | integer | Current page number |
| totalPages | integer | Total available pages |
| events | array | Array of event objects |

**Event Object Fields:**

| Field | Type | Description |
|-------|------|-------------|
| eventID | integer | Unique event identifier |
| title | string | Event title |
| description | string | Detailed event description |
| location | string | Event location/address |
| eventDate | string (ISO 8601) | Event date and time (UTC) |
| createdDate | string (ISO 8601) | Event creation timestamp (UTC) |
| status | string | Event status (scheduled, ongoing, completed, cancelled) |
| participantCount | integer | Current number of registered participants |
| capacity | integer | Maximum participant capacity |

**Error Responses:**

- **400 Bad Request** - Invalid query parameters
  ```json
  {
    "error": "Page must be greater than 0"
  }
  ```

- **401 Unauthorized** - Invalid or missing JWT token
  ```json
  {
    "error": "Invalid token"
  }
  ```

**Usage Example (cURL):**
```bash
curl -X GET "http://localhost:5000/api/events?page=1&pageSize=20" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Accept: application/json"
```

**Usage Example (JavaScript):**
```javascript
const token = localStorage.getItem('jwt_token');

const response = await fetch('http://localhost:5000/api/events?page=1&pageSize=20', {
  method: 'GET',
  headers: {
    'Authorization': `Bearer ${token}`,
    'Accept': 'application/json'
  }
});

const data = await response.json();
console.log(data.events);
```

**Usage Example (Python):**
```python
import requests

token = 'YOUR_JWT_TOKEN'
headers = {
    'Authorization': f'Bearer {token}',
    'Accept': 'application/json'
}

response = requests.get('http://localhost:5000/api/events', 
    params={'page': 1, 'pageSize': 20},
    headers=headers
)

data = response.json()
print(data['events'])
```

**Filtering Examples:**

Get only scheduled events:
```bash
GET /api/events?status=scheduled
```

Get completed events with pagination:
```bash
GET /api/events?status=completed&page=2&pageSize=10
```

---

## Request/Response Examples

### Example 1: Complete Login and Fetch Events Flow

```bash
# Step 1: Login
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "userName": "john.doe@example.com",
    "password": "SecurePass123"
  }' | jq .

# Response:
# {
#   "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
#   "expiration": "2026-05-22T22:00:00Z"
# }

# Step 2: Store token and use it to fetch events
TOKEN="eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."

curl -X GET "http://localhost:5000/api/events?page=1&pageSize=10" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Accept: application/json" | jq .
```

### Example 2: JavaScript Full Flow

```javascript
async function getEvents() {
  // Step 1: Login
  const loginResponse = await fetch('http://localhost:5000/api/auth/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      userName: 'john.doe@example.com',
      password: 'SecurePass123'
    })
  });

  const { token } = await loginResponse.json();
  
  // Step 2: Fetch events
  const eventsResponse = await fetch('http://localhost:5000/api/events', {
    headers: { 'Authorization': `Bearer ${token}` }
  });

  const data = await eventsResponse.json();
  return data.events;
}
```

---

## Status Codes

| Code | Name | Description |
|------|------|-------------|
| 200 | OK | Request successful |
| 201 | Created | Resource created successfully |
| 204 | No Content | Successful operation with no response body |
| 400 | Bad Request | Invalid request format or parameters |
| 401 | Unauthorized | Missing or invalid authentication token |
| 403 | Forbidden | Authenticated but insufficient permissions |
| 404 | Not Found | Resource not found |
| 500 | Internal Server Error | Server-side error |
| 503 | Service Unavailable | Server temporarily unavailable |

---

## Error Handling

### Standard Error Response Format

```json
{
  "error": "Error message describing what went wrong",
  "details": "Additional context (optional)",
  "timestamp": "2026-05-22T10:00:00Z"
}
```

### Common Error Scenarios

**1. Missing Authentication Token**
```json
{
  "error": "Authorization header missing",
  "timestamp": "2026-05-22T10:00:00Z"
}
```

**2. Expired Token**
```json
{
  "error": "Token expired",
  "timestamp": "2026-05-22T10:00:00Z"
}
```

**3. Invalid Credentials**
```json
{
  "error": "Invalid username or password"
}
```

**4. Validation Error**
```json
{
  "error": "Validation failed",
  "details": "Password must be at least 8 characters"
}
```

---

## Rate Limiting

*Rate limiting will be implemented in future versions.*

Current limits:
- No rate limiting in development environment
- Production will have limits (details TBD)

---

## Best Practices

### 1. Security

✓ **Always use HTTPS in production**
```
https://api.volonteen.com/api/endpoints
```

✓ **Store tokens securely**
```javascript
// Use secure storage, not localStorage for sensitive apps
sessionStorage.setItem('token', jwtToken);
```

✓ **Add token to request headers**
```javascript
headers: {
  'Authorization': `Bearer ${token}`
}
```

✗ **Never include token in URL parameters**
```javascript
// DON'T DO THIS
fetch(`/api/endpoint?token=${token}`)
```

### 2. Error Handling

✓ **Check response status**
```javascript
if (!response.ok) {
  const error = await response.json();
  console.error(error.error);
}
```

✓ **Handle token expiration**
```javascript
if (response.status === 401) {
  // Re-authenticate
  redirectToLogin();
}
```

### 3. Pagination

✓ **Use pagination for large datasets**
```
GET /api/events?page=1&pageSize=20
```

✓ **Check totalPages to determine if more data exists**
```javascript
if (data.page < data.totalPages) {
  // More pages available
}
```

### 4. Performance

✓ **Cache tokens with appropriate expiration**
✓ **Reuse connections when possible**
✓ **Use appropriate page sizes** (20-50 recommended)
✓ **Filter data on server side when possible**

### 5. API Versioning

Currently on v1.0. Future versions will be available at:
```
GET /api/v2/endpoints
```

---

## Support and Documentation

- **API Base URL:** http://localhost:5000
- **Documentation:** See included Swagger UI at `/swagger/index.html`
- **Support Email:** support@volonteen.com
- **Report Issues:** Create issue on project repository

---

**Last Updated:** May 22, 2026  
**Next Review:** August 22, 2026
