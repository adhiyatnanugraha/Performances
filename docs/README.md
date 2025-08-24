# 🧱 BergeBulk – Modular Monolith with Onion Architecture

## 📚 Overview

**BergeBulk** is a .NET project that follows a **Modular Monolith** approach with a layered **Onion Architecture**. Each feature domain (such as Users, Products, Orders) is organized into self-contained modules that include Domain, Application, Infrastructure, and API layers.

---

## 🗂️ Project Structure

```text
BergeBulk/
├── Modules/
│   ├── Users/
│   │   ├── Domain/
│   │   │   └── Entities/User.cs
│   │   │   └── Interfaces/IUserRepository.cs
│   │   ├── Application/
│   │   │   └── DTOs/UserDto.cs
│   │   │   └── Interfaces/IUserService.cs
│   │   │   └── Services/UserService.cs
│   │   ├── Infrastructure/
│   │   │   └── Persistence/UserRepository.cs
│   │   ├── API/
│   │   │   └── Controllers/UsersController.cs
│   │   └── UsersModule.cs
│   ├── Products/
│   │   └── (same structure as Users)
│   └── Orders/
│       └── (same structure as Users)
│
├── Shared/
│   └── Database
│   └── Helpers/
│
├── BergeBulk.API/
│   └── Program.cs
│   └── AppSettings.json
```

🧩 Onion Architecture Layers

1. Domain

    - Contains core business logic: entities, interfaces
    - Does not depend on any other layer

2. Application

    - Contains use cases, DTOs, services
    - Depends on Domain

3. Infrastructure

    - Contains database access, external services
    - Implements interfaces from Domain and Application

4. API
    - Contains modular API controllers
    - Depends on all layers
