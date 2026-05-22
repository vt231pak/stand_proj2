# System Specification Document (SSD)
## Volonteen Platform

**Project Name:** Volonteen - Volunteer & Charity Management Platform  
**Version:** 1.0  
**Date:** May 22, 2026  
**Status:** Active Development

---

## 1. Executive Summary

Volonteen is a comprehensive web-based platform designed to connect volunteers with charitable events, manage donations, and organize fundraising campaigns. The system provides a robust API-driven architecture supporting user authentication, event management, donation tracking, and fundraising coordination.

---

## 2. System Overview

### 2.1 Architecture

**Technology Stack:**
- **Backend:** ASP.NET Core 8.0
- **Database:** Microsoft SQL Server
- **Authentication:** JWT (JSON Web Tokens)
- **API Framework:** RESTful Web API
- **ORM:** Entity Framework Core

### 2.2 System Components

```
┌─────────────────────────────────────────┐
│      Client Layer (Web/Mobile)          │
├─────────────────────────────────────────┤
│     API Gateway & Authentication        │
├─────────────────────────────────────────┤
│   WebAPIVolonteen (REST API Services)   │
│  - AuthController                       │
│  - EventsController                     │
│  - DonationsController                  │
│  - FundraisingsController               │
│  - AccountController                    │
├─────────────────────────────────────────┤
│   Business Logic Layer                  │
│  - IVolonteenRepository                 │
│  - IDonationRepository                  │
│  - IFundraisingRepository               │
├─────────────────────────────────────────┤
│   Data Access Layer (Entity Framework)  │
├─────────────────────────────────────────┤
│   Database Layer (SQL Server)           │
│  - VolonteenDb                          │
│  - IdentityDb                           │
└─────────────────────────────────────────┘
```

---

## 3. Functional Requirements

### 3.1 Authentication Module
- User registration and account management
- JWT token generation and validation
- Role-based access control
- Password encryption and security

### 3.2 Events Management
- Create, read, update, and delete events
- Event filtering and search
- Event participation tracking
- Event status management

### 3.3 Donations Management
- Process donation transactions
- Donation history tracking
- Donation reporting
- Payment integration support

### 3.4 Fundraising Management
- Create and manage fundraising campaigns
- Track fundraising progress
- Goal management
- Campaign status monitoring

### 3.5 Account Management
- User profile management
- Account settings
- User preferences
- Notification management

---

## 4. Non-Functional Requirements

### 4.1 Performance
- API response time: < 500ms for standard queries
- Support for concurrent users: 1,000+
- Database query optimization

### 4.2 Security
- HTTPS/TLS encryption for all communication
- JWT token validation on protected endpoints
- SQL injection prevention (Parameterized queries)
- XSS protection
- CORS configuration

### 4.3 Scalability
- Stateless API design for horizontal scaling
- Database connection pooling
- Caching mechanisms

### 4.4 Availability
- 99.5% uptime target
- Automated backups
- Error logging and monitoring

---

## 5. Database Schema

### 5.1 Key Entities

**Events Table:**
- EventID (Primary Key)
- Title
- Description
- Location
- EventDate
- CreatedDate
- Status

**Users Table (Identity):**
- Id (Primary Key)
- UserName
- Email
- PasswordHash
- CreatedDate

**Donations Table:**
- DonationID (Primary Key)
- UserId (Foreign Key)
- Amount
- DonationDate
- Status

**Fundraisings Table:**
- FundraisingID (Primary Key)
- Title
- GoalAmount
- CurrentAmount
- CreatedDate
- EndDate

---

## 6. API Endpoints Overview

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|----------------|
| POST | /api/auth/login | Authenticate user and get JWT token | No |
| GET | /api/events | Retrieve all events | Yes |
| GET | /api/events/{id} | Retrieve specific event | Yes |
| POST | /api/events | Create new event | Yes |
| PUT | /api/events/{id} | Update event | Yes |
| DELETE | /api/events/{id} | Delete event | Yes |
| GET | /api/donations | Retrieve all donations | Yes |
| POST | /api/donations | Create new donation | Yes |
| GET | /api/fundraisings | Retrieve all fundraisings | Yes |
| POST | /api/fundraisings | Create new fundraising | Yes |

---

## 7. Security Architecture

### 7.1 Authentication Flow
1. User submits credentials (username/password)
2. Server validates against Identity database
3. JWT token generated with user claims
4. Token returned to client (expires in 3 hours)
5. Client includes token in Authorization header
6. Server validates token on protected endpoints

### 7.2 Authorization
- All endpoints except `/api/auth/login` require valid JWT token
- Role-based access control implemented via Identity roles
- User claims included in JWT payload

### 7.3 Data Protection
- Passwords hashed using ASP.NET Identity
- Sensitive data encrypted at rest (recommended)
- HTTPS enforced in production

---

## 8. Error Handling

Standard HTTP status codes are used:
- **200 OK** - Successful request
- **201 Created** - Resource created successfully
- **204 No Content** - Successful deletion/update
- **400 Bad Request** - Invalid input
- **401 Unauthorized** - Authentication required
- **403 Forbidden** - Access denied
- **404 Not Found** - Resource not found
- **500 Internal Server Error** - Server error

---

## 9. Deployment

### 9.1 Development Environment
- Local SQL Server instance
- Visual Studio IDE
- IIS Express

### 9.2 Production Environment
- Cloud hosting (Azure/AWS/etc.)
- Managed SQL Server database
- IIS/Kestrel server
- Environment-specific configuration

---

## 10. Future Enhancements

- Mobile application support
- Real-time notifications
- Advanced reporting and analytics
- Integration with payment gateways
- Multi-language support
- API rate limiting and throttling
- WebSocket support for real-time updates

---

**Document Approved By:** System Architecture Team  
**Last Updated:** May 22, 2026
