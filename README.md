# School Management API

API para gerenciamento escolar multi-tenant construida com ASP.NET Core 8.0 e MongoDB.

## Stack

- **ASP.NET Core 8.0**
- **MongoDB** (multi-tenant - um banco por escola)
- **JWT** para autenticacao/autorizacao
- **QuestPDF** para geracao de PDFs
- **Swagger/OpenAPI** para documentacao interativa

## Estrutura do Projeto

```
SchoolManagementApi/
├── Controllers/              # Endpoints HTTP
├── DTOs/                     # Data Transfer Objects (por feature)
├── Models/                   # Entidades de dominio
│   ├── Admin/                # SuperAdminUser, School, GradingConfiguration
│   ├── Tenant/               # User, Class, Subject, Grade, Attendance, Report, AcademicYear
│   └── Enums/                # UserRole, AttendanceStatus, Bimester, ClassType
├── Services/                 # Camada de logica de negocio
├── Repositories/             # Camada de acesso a dados
│   ├── Admin/                # Repositorios do banco admin
│   ├── Tenant/               # Repositorios por escola
│   └── Interfaces/           # Contratos dos repositorios
├── Infrastructure/           # Concerns transversais
│   ├── Auth/                 # JWT, Password Hashing, Tenant Context
│   ├── Middleware/           # Exception handling, Tenant resolution
│   └── MongoDb/              # Configuracao do banco
├── Configuration/            # Classes de settings
├── Extensions/               # Setup de injecao de dependencia
├── Filters/                  # Filtros de autorizacao
├── Program.cs                # Startup da aplicacao
├── appsettings.json          # Configuracao
└── Dockerfile                # Containerizacao Docker
```

## Como Rodar

### Pre-requisitos

- **.NET 8.0 SDK** ou superior
- **MongoDB** rodando na porta 27017

### 1. Subir o MongoDB

```bash
# Via Docker
docker run -d -p 27017:27017 --name mongodb mongo:latest

# Ou usar MongoDB Community instalado localmente
mongod
```

### 2. Rodar a API

```bash
cd SchoolManagementApi
dotnet run
```

### 3. Acessar

- **Swagger UI**: http://localhost:5161/swagger
- **Health Check**: http://localhost:5161/health

### Via Docker

```bash
docker build -t school-management-api .
docker run -d -p 8080:8080 -e "MongoDb__ConnectionString=mongodb://host.docker.internal:27017" --name school-api school-management-api
# Acessar: http://localhost:8080/swagger
```

### Via Visual Studio

1. Abrir `SchoolManagementApi.sln`
2. Selecionar perfil "http" ou "https"
3. Pressionar F5

## Credenciais Padrao

O SuperAdmin e criado automaticamente no primeiro startup:

- **Email**: `admin@schoolmanagement.com`
- **Senha**: `Admin@123456`

---

## Arquitetura Multi-Tenant

O sistema usa **um banco admin** (`school_admin`) e **um banco separado por escola**.

- **Banco admin**: colecoes `schools` e `super_admins`
- **Banco tenant** (por escola): colecoes `users`, `academic_years`, `classes`, `curriculum_areas`, `subjects`, `grade_records`, `attendance_records`, `development_reports`

A resolucao do tenant acontece via:
- Claim `school_id` no JWT, ou
- Header `X-School-Id` na request

---

## Roles e Permissoes

| Role            | Acesso                                                        |
|-----------------|---------------------------------------------------------------|
| **SuperAdmin**  | Acesso total a todos os endpoints (requer header `X-School-Id` para endpoints de escola) |
| **Admin**       | Tudo dentro da escola (usuarios, turmas, curriculo, ano letivo) |
| **Coordinator** | Usuarios, turmas, notas, frequencia, relatorios               |
| **Teacher**     | Notas, frequencia, relatorios (das suas turmas)               |
| **Student**     | Consulta (a ser implementado no frontend)                     |

> **Nota:** O SuperAdmin nao pertence a nenhuma escola. Para acessar endpoints que exigem tenant (usuarios, turmas, notas, etc.), ele deve enviar o header `X-School-Id` com o ID da escola desejada.

---

## Endpoints da API

### Autenticacao (`/api/auth`)

| Metodo | Rota                    | Auth | Descricao                                             |
|--------|-------------------------|------|-------------------------------------------------------|
| POST   | `/super-admin/login`    | Nao  | Login do super admin (retorna JWT + refresh token)    |
| POST   | `/login`                | Nao  | Login de usuario da escola (requer header X-School-Id)|
| POST   | `/refresh`              | Sim  | Renovar access token usando refresh token             |
| GET    | `/me`                   | Sim  | Dados do usuario autenticado                          |

**Request de login:**
```json
{ "email": "string", "password": "string" }
```

**Response de login:**
```json
{
  "accessToken": "jwt-token",
  "refreshToken": "refresh-token",
  "expiresAt": "2025-01-01T00:00:00Z",
  "user": {
    "id": "objectId",
    "fullName": "string",
    "email": "string",
    "role": "Admin",
    "schoolId": "objectId",
    "schoolSlug": "string"
  }
}
```

### Escolas (`/api/schools`) - SuperAdmin

| Metodo | Rota                    | Descricao                    |
|--------|-------------------------|------------------------------|
| GET    | `/`                     | Listar todas as escolas      |
| GET    | `/{id}`                 | Buscar escola por ID         |
| POST   | `/`                     | Criar nova escola            |
| PUT    | `/{id}`                 | Atualizar escola             |
| PATCH  | `/{id}/toggle-active`   | Ativar/desativar escola      |

**Request de criacao:**
```json
{
  "name": "string",
  "slug": "string",
  "cnpj": "string",
  "email": "string",
  "phone": "string",
  "city": "string",
  "state": "string"
}
```

### Usuarios (`/api/users`) - Admin/Coordinator

| Metodo | Rota                    | Role             | Descricao                          |
|--------|-------------------------|------------------|------------------------------------|
| GET    | `/`                     | Admin/Coordinator| Listar usuarios (filtro: ?role=)   |
| GET    | `/{id}`                 | Admin/Coordinator| Buscar usuario por ID              |
| POST   | `/`                     | Admin            | Criar usuario                      |
| PUT    | `/{id}`                 | Admin            | Atualizar usuario                  |
| PATCH  | `/{id}/toggle-active`   | Admin            | Ativar/desativar usuario           |

**Request de criacao:**
```json
{
  "fullName": "string",
  "email": "string",
  "password": "string",
  "role": "Teacher | Student | Coordinator | Admin",
  "cpf": "string (opcional)",
  "phone": "string (opcional)",
  "dateOfBirth": "datetime (opcional)",
  "registrationNumber": "string (opcional, alunos)",
  "parentName": "string (opcional, alunos)"
}
```

### Ano Letivo (`/api/academic-years`) - Admin

| Metodo | Rota                    | Descricao                      |
|--------|-------------------------|--------------------------------|
| GET    | `/`                     | Listar anos letivos            |
| GET    | `/{id}`                 | Buscar ano letivo por ID       |
| POST   | `/`                     | Criar ano letivo               |
| PUT    | `/{id}`                 | Atualizar ano letivo           |
| PATCH  | `/{id}/set-active`      | Definir como ano ativo         |

**Request:**
```json
{
  "year": 2025,
  "totalSchoolDays": 200,
  "startDate": "2025-02-01",
  "endDate": "2025-12-15"
}
```

### Curriculo (`/api/curriculum`) - Admin/Coordinator

**Areas Curriculares:**

| Metodo | Rota            | Descricao                    |
|--------|-----------------|------------------------------|
| GET    | `/areas`        | Listar areas curriculares    |
| POST   | `/areas`        | Criar area curricular        |
| PUT    | `/areas/{id}`   | Atualizar area curricular    |

**Disciplinas:**

| Metodo | Rota              | Descricao                              |
|--------|-------------------|----------------------------------------|
| GET    | `/subjects`       | Listar disciplinas (filtro: ?curriculumAreaId=) |
| POST   | `/subjects`       | Criar disciplina                       |
| PUT    | `/subjects/{id}`  | Atualizar disciplina                   |

**Request de disciplina:**
```json
{
  "name": "Matematica",
  "curriculumAreaId": "objectId",
  "annualWorkloadHours": 120,
  "displayOrder": 1
}
```

### Turmas (`/api/classes`) - Admin/Coordinator

| Metodo | Rota                              | Descricao                          |
|--------|-----------------------------------|------------------------------------|
| GET    | `/`                               | Listar turmas (filtro: ?academicYearId=) |
| GET    | `/{id}`                           | Detalhes da turma                  |
| POST   | `/`                               | Criar turma                        |
| POST   | `/{id}/teachers`                  | Vincular professor + disciplina    |
| DELETE | `/{id}/teachers`                  | Remover vinculo (?teacherId&subjectId) |
| POST   | `/{id}/students`                  | Matricular alunos                  |
| DELETE | `/{id}/students/{studentId}`      | Remover aluno da turma             |

**Request de criacao:**
```json
{
  "name": "5A",
  "type": "Infantil | Fundamental",
  "academicYearId": "objectId",
  "gradeLevel": "5o Ano",
  "shift": "Matutino"
}
```

**Vincular professor:**
```json
{ "teacherId": "objectId", "subjectId": "objectId" }
```

**Matricular alunos:**
```json
{ "studentIds": ["objectId1", "objectId2"] }
```

### Notas (`/api/classes/{classId}/grades`) - Teacher/Coordinator/Admin

| Metodo | Rota               | Descricao                                      |
|--------|--------------------|-------------------------------------------------|
| GET    | `/?subjectId=X`    | Grade de notas (planilha completa por disciplina)|
| POST   | `/?subjectId=X`    | Lancar/atualizar notas                          |

**Request de lancamento:**
```json
{
  "entries": [
    {
      "studentId": "objectId",
      "unitGrades": { "1": 8.5, "2": 7.0, "3": 9.0 },
      "recoveryGrade": 6.5
    }
  ]
}
```

**Response (grade de notas):**
```json
{
  "classId": "objectId",
  "className": "5A",
  "subjectId": "objectId",
  "subjectName": "Matematica",
  "unitsPerSemester": 3,
  "totalUnits": 6,
  "students": [
    {
      "studentId": "objectId",
      "studentName": "Joao",
      "registrationNumber": "2025001",
      "unitGrades": { "1": 8.5, "2": 7.0, "3": 9.0 },
      "semester1Average": 8.17,
      "semester2Average": null,
      "annualAverage": null,
      "recoveryGrade": null,
      "finalGrade": null
    }
  ]
}
```

**Logica de calculo:**
- `Semester1Average` = media das unidades 1 ate UnitsPerSemester
- `Semester2Average` = media das unidades (UnitsPerSemester+1) ate TotalUnits
- `AnnualAverage` = (Semester1Average + Semester2Average) / 2
- `FinalGrade` = max(AnnualAverage, RecoveryGrade) se houver recuperacao

### Frequencia (`/api/classes/{classId}/attendance`) - Teacher/Coordinator/Admin

| Metodo | Rota                          | Descricao                           |
|--------|-------------------------------|--------------------------------------|
| GET    | `/?month=3&year=2025`         | Grid mensal de frequencia            |
| POST   | `/`                           | Registrar chamada diaria             |
| GET    | `/annual-summary?year=2025`   | Resumo anual (% de presenca)         |

**Request de chamada:**
```json
{
  "day": 15,
  "month": 3,
  "year": 2025,
  "entries": [
    { "studentId": "objectId", "status": "Present | Absent | Justified" }
  ]
}
```

**Response do grid mensal:**
```json
{
  "classId": "objectId",
  "className": "5A",
  "month": 3,
  "year": 2025,
  "students": [
    {
      "studentId": "objectId",
      "studentName": "Joao",
      "days": { "1": "Present", "2": "Absent", "3": "Justified" },
      "totalPresences": 18,
      "totalAbsences": 2,
      "totalJustified": 1
    }
  ]
}
```

### Relatorios de Desenvolvimento (`/api/classes/{classId}/reports`) - Teacher/Coordinator/Admin

| Metodo | Rota                   | Descricao                              |
|--------|------------------------|----------------------------------------|
| GET    | `/?bimester=1`         | Listar relatorios do bimestre          |
| POST   | `/`                    | Criar/atualizar relatorio              |
| POST   | `/{reportId}/sign`     | Assinar relatorio                      |

**Request de relatorio:**
```json
{
  "studentId": "objectId",
  "bimester": 1,
  "reportText": "O aluno demonstrou excelente desempenho..."
}
```

**Response:**
```json
{
  "id": "objectId",
  "studentId": "objectId",
  "studentName": "Joao",
  "classId": "objectId",
  "className": "5A",
  "bimester": "First",
  "reportText": "O aluno demonstrou excelente desempenho...",
  "signatures": [
    { "signedBy": "Prof. Maria", "role": "Teacher", "signedAt": "2025-04-01T10:00:00Z" }
  ],
  "createdAt": "2025-03-15T08:00:00Z",
  "updatedAt": "2025-04-01T10:00:00Z"
}
```

### Geracao de PDFs (`/api/pdf`) - Usuarios autorizados

| Metodo | Rota                                   | Descricao                          |
|--------|----------------------------------------|------------------------------------|
| GET    | `/classes/{classId}/attendance-sheet`   | PDF de frequencia (?month&year)    |
| GET    | `/classes/{classId}/grade-sheet`        | PDF de notas (?subjectId)          |
| GET    | `/classes/{classId}/reports`            | PDF de relatorios (?bimester)      |
| GET    | `/classes/{classId}/full-diary`         | PDF diario completo                |

Retorna arquivo PDF binario (`Content-Type: application/pdf`).

---

## Modelos de Dominio

### Escola (banco admin)
```
School {
  id, name, slug, cnpj, email, phone, city, state,
  databaseName, isActive, plan,
  gradingConfig: { totalUnits, unitsPerSemester, minimumPassingGrade },
  createdAt, updatedAt
}
```

### Usuario (banco tenant)
```
User {
  id, fullName, email, passwordHash, role,
  cpf, phone, dateOfBirth,
  registrationNumber (alunos), parentName (alunos),
  isActive, refreshToken, refreshTokenExpiryTime,
  createdAt, updatedAt
}
```

### Turma
```
Class {
  id, name, type (Infantil/Fundamental),
  academicYearId, gradeLevel, shift,
  teacherAssignments: [{ teacherId, subjectId }],
  studentIds: [objectId],
  createdAt, updatedAt
}
```

### Registro de Notas
```
GradeRecord {
  id, studentId, classId, subjectId, academicYearId,
  unitGrades: { "1": 8.5, "2": 7.0, ... },   // chaves sao strings
  semester1Average, semester2Average, annualAverage,
  recoveryGrade, finalGrade,
  updatedAt
}
```

### Registro de Frequencia
```
AttendanceRecord {
  id, studentId, classId, month, year,
  days: { "1": "Present", "2": "Absent", ... },   // chaves sao strings
  updatedAt
}
```

### Relatorio de Desenvolvimento
```
DevelopmentReport {
  id, studentId, classId, academicYearId,
  bimester (1-4), reportText,
  signatures: [{ signedBy, role, signedAt }],
  createdAt, updatedAt
}
```

### Enums
- **UserRole**: SuperAdmin, Admin, Coordinator, Teacher, Student
- **AttendanceStatus**: Present, Absent, Justified
- **Bimester**: First=1, Second=2, Third=3, Fourth=4
- **ClassType**: Infantil, Fundamental

---

## Autenticacao

### Fluxo

1. **Login**: `POST /api/auth/login` com email/senha (+ header `X-School-Id` para usuarios de escola)
2. **Receber tokens**: access token JWT (60min) + refresh token (30 dias)
3. **Usar API**: enviar `Authorization: Bearer <accessToken>` em todas as requests
4. **Renovar**: `POST /api/auth/refresh` quando o access token expirar

### Claims do JWT
- `sub`: ID do usuario
- `email`: email do usuario
- `role`: role (Admin, Teacher, etc.)
- `school_id`: ID da escola
- `school_slug`: slug da escola

---

## Configuracao

### appsettings.json

```json
{
  "MongoDb": {
    "ConnectionString": "mongodb://localhost:27017",
    "AdminDatabaseName": "school_admin"
  },
  "Jwt": {
    "Secret": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "SchoolManagementApi",
    "Audience": "SchoolManagementApp",
    "AccessTokenExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 30
  },
  "SuperAdmin": {
    "DefaultEmail": "admin@schoolmanagement.com",
    "DefaultPassword": "Admin@123456"
  },
  "AllowedOrigins": ["http://localhost:4200"]
}
```

### CORS

Configurado para `http://localhost:4200` por padrao. Para alterar, edite `AllowedOrigins` no `appsettings.json`.

---

## Fluxo Tipico de Uso (ordem para testar)

1. **Login como SuperAdmin** → criar escola
2. **Login como Admin da escola** (com header `X-School-Id`) → criar ano letivo
3. **Criar areas curriculares** e disciplinas
4. **Criar usuarios** (professores e alunos)
5. **Criar turmas** → vincular professores e matricular alunos
6. **Lancar notas** e registrar frequencia
7. **Criar relatorios** de desenvolvimento
8. **Gerar PDFs**
