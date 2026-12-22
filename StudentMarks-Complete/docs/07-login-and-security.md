# 7. Login and security

Two words that sound the same:

- **Authentication:** who are you?
- **Authorization:** what can you do?

Real world: at an airport, the passport check is
authentication. The boarding pass is authorization.

## Two ways to log in

| Client             | Gets   | Address           |
| ------------------ | ------ | ----------------- |
| Browser (React)    | Cookie | /api/auth/login   |
| Mobile app, Postman| JWT    | /api/auth/token   |

Both use the same `AuthService`, the same claims and
the same `[Authorize]`.

## Cookie: how it works

1. React sends user name and password.
2. The API checks the hash.
3. The API sends an encrypted cookie. Inside: name,
   role, roll number.
4. The browser sends the cookie with every request.
5. `UseAuthentication` opens it and fills `User`.

Three important settings in `Program.cs`:

| Setting          | Protects against              |
| ---------------- | ----------------------------- |
| HttpOnly         | JavaScript stealing the cookie (XSS) |
| SameSite=Strict  | Other websites using it (CSRF) |
| Secure           | Reading it on open Wi-Fi      |

## JWT: how it works

JWT means JSON Web Token. It has three parts with dots
between them:

```
header.payload.signature
```

- **Header:** which algorithm.
- **Payload:** the claims and the expiry time.
- **Signature:** made with the secret key.

If someone changes "Student" to "Teacher" in the
payload, the signature is wrong and the API gives 401.

**Important:** everyone can **read** a JWT. It is
signed, not encrypted. Never put a secret inside. Copy
a token to https://jwt.ms and look.

### The classes

**JwtSettings** - issuer, audience, expiry time (30
minutes) and the key. The creator and the checker must
use the same values.

**TokenService** - fills a `SecurityTokenDescriptor`
and creates the token.

**AddJwtBearer** in `Program.cs` - checks each token:
issuer, audience, signature and time.

### The key

- On your computer: random at every start. So after a
  restart, get a new token.
- On the server: set `Jwt:Key` with 32 or more
  characters. If it is missing, the app does not start.
  This is better than starting with a weak key.

## How one API accepts both

```csharp
.AddPolicyScheme(CookieOrToken, ...)
```

It looks at the request. If there is a header
`Authorization: Bearer ...`, it uses the JWT. If not,
it uses the cookie.

## Cookie or JWT?

| Point             | Cookie           | JWT          |
| ----------------- | ---------------- | ------------ |
| Browser           | Best             | Risky to store |
| Mobile app        | Not easy         | Best         |
| Log out           | Easy             | Hard: valid until it expires |
| Many services     | Not easy         | Best         |

**Why not keep a JWT in localStorage?** Any JavaScript
on the page can read it. One bad script steals the
login.

## Account lock

5 wrong passwords lock the account for 15 minutes. It
stops a program that tries thousands of passwords. The
logic is in `AuthService`.

## What we did not build

Know these for an interview:

- **Refresh token:** gets a new JWT without a new
  login. Good exercise for you.
- After a password change, a login on another device
  still works until it expires. A real app has a
  "security stamp" that it checks.
- Login with Google (OAuth and OpenID Connect).

## Security checklist of this app

| Attack          | Our protection                |
| --------------- | ----------------------------- |
| SQL injection   | Parameters, whitelist         |
| XSS             | React escapes text, HttpOnly  |
| CSRF            | SameSite=Strict               |
| IDOR            | `CanView`                     |
| Password guess  | Account lock                  |
| Stolen database | Hash with salt                |
| Big upload      | 1 MB and 500 rows             |

## Try it

Open `StudentMarks.Api.http` in Visual Studio. Get a
token and call the API with it.

## Interview questions

1. Authentication and authorization?
2. What are the three parts of a JWT?
3. Can a user change the role inside a JWT?
4. Cookie or JWT for a React app? Why?
5. What is a claim?
6. What are XSS and CSRF?
