# 📬 Postane — ASP.NET Core Identity Email Application

[🇹🇷 Türkçe](README.md) | 🇬🇧 English

A corporate-style email application where users can send messages to each other, built for the M&Y Akademi 12th Term **Project 02: Identity Email Case**.

The whole flow is built on **ASP.NET Core MVC + Identity**: registration, 6-digit email verification, sign-in and account lockout, then inbox/sent, drafts, starred messages, trash, labels and a dashboard powered by Chart.js. Every piece of data in the app comes from the database. There is no static data.

---

## 🖼️ Screenshots

| Sign In | Sign Up | Email Verification |
|---|---|---|
| ![Sign In](docs/screenshots/giris.png) | ![Sign Up](docs/screenshots/kayit.png) | ![Verification](docs/screenshots/dogrulama.png) |

| Dashboard | Inbox |
|---|---|
| ![Dashboard](docs/screenshots/dashboard.png) | ![Inbox](docs/screenshots/gelen-kutusu.png) |

| New Message (multiple recipients + CC) | Team Selection |
|---|---|
| ![New Message](docs/screenshots/yeni-mesaj.png) | ![Team Selection](docs/screenshots/yeni-mesaj-ekip.png) |

| Message Detail (To + Cc) | Profile |
|---|---|
| ![Message Detail](docs/screenshots/mesaj-detay.png) | ![Profile](docs/screenshots/profil.png) |

| 401 Page | 404 Page |
|---|---|
| ![401](docs/screenshots/401.png) | ![404](docs/screenshots/404.png) |

> The UI language of the application is Turkish.

---

## 🛠️ Tech Stack

| Area | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET 9) |
| Identity | ASP.NET Core Identity |
| ORM / Database | Entity Framework Core (Code First) + SQL Server |
| Email delivery | MailKit / MimeKit (SMTP) |
| Charts | Chart.js |
| UI | Bootstrap 5, Bootstrap Icons |
| Secrets | .NET User Secrets |

---

## ✨ Features

### 🔐 Authentication
- Sign-up form (server- and client-side validation with DataAnnotations)
- **6-digit verification code** sent by email after sign-up (MailKit), valid for **3 minutes**
- **Resend code** (the previous code is invalidated automatically)
- Users with an unconfirmed email cannot sign in and are redirected to the verification page
- **Account lockout** after wrong passwords (5 attempts)
- Sign out (POST + anti-forgery token)
- **Forgot password**: single-use reset link using an Identity token
- Mail pages are protected with `[Authorize]`; the auth cookie lasts 60 minutes (sliding expiration)

### ✉️ Messaging
- **Inbox**, **Sent**, **New Message**, **Message Detail**
- Opening a message marks it as **read** for the recipient (read ticks on the sender's side)
- A user who tries to open someone else's message URL gets a **403**
- The navbar shows the signed-in user's name, email and photo
- Sidebar **unread / draft / starred** counters come from the database

### 🗂️ Mailbox Actions
- ⭐ **Starred messages** (per user)
- 🗑️ **Trash**: per-user soft delete and restore (a recipient deleting a message does not affect the sender's mailbox)
- ☑️ **Bulk actions**: mark selected messages as read / unread and delete them
- 📝 **Drafts**: save, edit and send from a draft
- 🏷️ **6 labels** (Work, Personal, Education, Important, Finance, Social): choose a label for a message and filter by label

### 👤 Profile
- Edit first name, last name and "about me"
- **Profile photo upload** (extension and 2 MB size checks, the old photo is deleted automatically)

### 📊 Dashboard
- 6 counter cards: received, unread, sent, drafts, starred, trash
- **Last 7 days** received/sent messages chart (Chart.js, bar)
- Received messages **by label** (Chart.js, doughnut)

### 🚧 Error Pages
- One shared, themed error page for **401, 403, 404 and 500**
- Automatic routing with `UseStatusCodePagesWithReExecute` and `UseExceptionHandler`

### 🚀 Extra Feature: Multiple Recipients, CC and Team Groups
- The **To** field accepts several comma-separated recipients
- A **Cc** field. If the same person is in both To and Cc, only one record is created
- Unregistered addresses are listed together in a single error message
- **My Teams**: create groups from people you write to often, then add the whole team to the recipients with one selection on the New Message screen

---

## 🧩 Data Model

```
AppUser (IdentityUser)
 ├─ Name, Surname, Description, ImageUrl
 └─ ValidCode, ValidCodeExpiresAt        → email verification code

Message                                  → the message itself
 ├─ SenderId → AppUser
 ├─ Subject, MessageDetail, SendDate
 ├─ IsDraft, IsDeletedBySender
 ├─ CategoryId? → Category
 └─ Recipients → MessageRecipient[]

MessageRecipient                         → one row per recipient
 ├─ MessageId → Message, ReceiverId → AppUser
 ├─ Type (To / Cc)
 └─ IsRead, ReadDate, IsStarred, IsDeleted

Category                                 → 6 labels (seeded with HasData)
TeamGroup                                → Name, OwnerId, MemberEmails
```

**Why `MessageRecipient`?** Read, starred and deleted states are different for each user. A message sent to 3 people = 1 `Message` + 3 `MessageRecipient` rows. This one structure handles CC, multiple recipients and a per-user trash. Because two delete paths from a user to a recipient row would cause a "multiple cascade paths" error in SQL Server, the user relationships are set to `Restrict`.

---

## ⚙️ Setup

**Requirements:** .NET 9 SDK, SQL Server (Express is enough), Visual Studio 2022 or the `dotnet` CLI, and a Gmail account with an app password (or any other SMTP server).

### 1. Clone the project
```bash
git clone https://github.com/yaren-kasimoglu/MyAcademy_IdentityEmail.git
cd MyAcademy_IdentityEmail/MyAcademy_IdentityEmail
```

### 2. Database connection
Edit the connection string in the `OnConfiguring` method of `Context/EmailContext.cs` to match your SQL Server:
```csharp
optionsBuilder.UseSqlServer("Server=YOUR_SERVER;Database=IdentityEmailDb;integrated security=true;trust server certificate=true");
```

### 3. Add the SMTP settings to User Secrets
The SMTP password is never stored in code or in `appsettings.json`. In Visual Studio, right-click the project → **Manage User Secrets**, or in a terminal:
```bash
dotnet user-secrets set "SmtpSettings:Host" "smtp.gmail.com"
dotnet user-secrets set "SmtpSettings:Port" "587"
dotnet user-secrets set "SmtpSettings:SenderName" "Postane"
dotnet user-secrets set "SmtpSettings:SenderEmail" "your-address@gmail.com"
dotnet user-secrets set "SmtpSettings:Password" "your-gmail-app-password"
```
> For Gmail, use an **App Password** created in your Google account, not your normal password.

### 4. Create the database
Package Manager Console:
```powershell
Update-Database
```
or CLI:
```bash
dotnet ef database update
```
The 6 labels are added automatically by the migration.

### 5. Run
```bash
dotnet run
```
Sign up → enter the 6-digit code from your email → sign in.

---

## 📁 Project Structure (summary)

```
Controllers/     Register, Login, Message, Profile, Dashboard, Team, ErrorPages
Entities/        AppUser, Message, MessageRecipient, Category, TeamGroup
Models/          ViewModels (sign-up, sign-in, message, profile, dashboard, password reset)
Services/        EmailService (SMTP delivery with MailKit)
ViewComponents/  Sidebar, Navbar, Style, Scripts
Views/           Razor views (_AuthLayout and the mail layout)
```

---

## 👩‍💻 Developer

**Yaren Kasimoglu** · [GitHub](https://github.com/yaren-kasimoglu)

This project was developed for learning purposes as part of the M&Y Akademi training program.
