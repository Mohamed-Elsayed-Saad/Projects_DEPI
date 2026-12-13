# EmailJS OTP setup

The MVC application sends registration OTP messages through EmailJS from the
server. The OTP is generated and verified by the application; the browser never
receives the EmailJS private key.

## 1. Create the EmailJS service and OTP template

In the EmailJS dashboard:

1. Connect the mailbox/service that should send the emails and copy its **Service ID**.
2. Create an email template and copy its **Template ID**.
3. Set **To Email** to `{{email}}`.
4. Use these dynamic variables in the template body:

   - `{{purpose}}` for the verification purpose
   - `{{otp_code}}` for the six-digit OTP
   - `{{valid_minutes}}` for the expiration period
   - `{{app_name}}` for the application name

   The existing Password Reset template already uses these variables. Change
   its subject from “Reset your password” to an account verification subject
   before using it for registration OTPs.
5. From **Account** settings, copy the **Public Key** and **Private Key**.

## 2. Store the EmailJS keys locally

Run these from the repository folder, replacing placeholders locally. Do not
commit or send the private key:

```powershell
dotnet user-secrets --project .\AidAmena\AidAmena.PL\AidAmena.PL.csproj set "EmailJs:ServiceId" "service_id"
dotnet user-secrets --project .\AidAmena\AidAmena.PL\AidAmena.PL.csproj set "EmailJs:TemplateId" "template_id"
dotnet user-secrets --project .\AidAmena\AidAmena.PL\AidAmena.PL.csproj set "EmailJs:PublicKey" "public_key"
dotnet user-secrets --project .\AidAmena\AidAmena.PL\AidAmena.PL.csproj set "EmailJs:PrivateKey" "private_key"
```

Then restart the ASP.NET Core app and register with an email address you can
access. Check Inbox and Spam for the OTP. Failed EmailJS responses are written
to the Visual Studio Output logs.
