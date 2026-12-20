# Reports

## Part 1: Session vs Cookie vs Local Storage

Web applications need places to keep small pieces of information. Three common choices are session, cookies, and local storage.

### Session

- **Where it is stored:** Usually on the server. The browser normally keeps only a session ID in a cookie.
- **Who can read it:** The server application can read the session data. The browser can read the session ID, but normally cannot read the server-side data directly.
- **Size limit:** The exact limit depends on the session provider and server configuration. It is intended for small amounts of data, not large objects.
- **Expiry:** It normally expires after a period of inactivity or when the session ends. The timeout is controlled by the application.
- **Sent to the server automatically:** The session ID cookie is sent automatically with requests. The actual session data stays on the server.
- **Security notes:** Do not put passwords or sensitive information in session without proper protection. A stolen session ID can allow someone to use another user's session. Use HTTPS and a secure session configuration.

In ASP.NET Core MVC, session data can be accessed with `HttpContext.Session`. Session must first be enabled and configured in the application.

### Cookie

- **Where it is stored:** In the user's web browser.
- **Who can read it:** The browser stores it. The server receives it on matching requests. JavaScript can read it unless the cookie has the `HttpOnly` flag.
- **Size limit:** Usually about 4 KB per cookie. There can also be browser limits on the number of cookies for a site.
- **Expiry:** A cookie can expire when the browser closes, or it can have a fixed expiration date or lifetime.
- **Sent to the server automatically:** Yes. The browser sends matching cookies automatically with requests.
- **Security notes:** Use HTTPS and the `Secure` flag so the cookie is not sent over an unencrypted connection. Use `HttpOnly` to reduce JavaScript access. Use `SameSite` settings to reduce cross-site request attacks. Do not store plain passwords in cookies.

In ASP.NET Core MVC, cookies can be written with `Response.Cookies.Append` and read with `Request.Cookies`.

The login in this project uses an **ASP.NET Core authentication cookie**. After a successful login, ASP.NET Core signs in the user and stores an encrypted authentication ticket in a cookie. The cookie is then used to identify the user on later requests.

### Local Storage

- **Where it is stored:** In the user's browser, separately for each website origin.
- **Who can read it:** JavaScript running on the same origin can read it. The server cannot read it automatically.
- **Size limit:** Usually about 5 to 10 MB per origin, depending on the browser.
- **Expiry:** It does not normally expire automatically. It stays until the user or application removes it, or the browser clears site data.
- **Sent to the server automatically:** No. JavaScript must read the value and send it in a request if the server needs it.
- **Security notes:** Any JavaScript running on the page can usually read it. Therefore, do not store passwords, authentication secrets, or other highly sensitive values there. A cross-site scripting (XSS) bug can expose local storage data.

In ASP.NET Core MVC, local storage is used in JavaScript, for example:

```javascript
localStorage.setItem("theme", "dark");
const theme = localStorage.getItem("theme");
```

### Comparison table

| Feature | Session | Cookie | Local storage |
|---|---|---|---|
| Main storage location | Server | Browser | Browser |
| Read by JavaScript | Usually only the session ID | Yes, unless `HttpOnly` | Yes, same-origin JavaScript |
| Approximate size | Small; depends on provider | About 4 KB per cookie | About 5–10 MB per origin |
| Expiration | Timeout or session end | Configurable expiration | No automatic expiration by default |
| Sent to server automatically | Session ID only | Yes | No |
| Good for | Temporary server-side data | Small request data and authentication tickets | Browser-only preferences and cached data |
| Main security concern | Stolen session ID | Theft or misuse of the cookie | XSS can read the data |

### When to use each one

- **Use session** when the server needs temporary data across several requests, such as a multi-step form or a shopping cart. Keep the data small.
- **Use cookies** when the browser must send a small value to the server on each matching request, such as preferences or an authentication ticket. Protect cookies with secure settings.
- **Use local storage** for non-sensitive browser-only settings, such as a theme choice or a language preference. Do not use it for passwords or authentication tokens unless a carefully designed security model requires it.

## Part 2: Service Layer

### What is a service layer?

A service layer is a group of classes that contains application and business logic. It sits between controllers and repositories.

A controller should receive the request, call the right service, and return a response. The service should decide what the application needs to do. It can validate rules, calculate results, coordinate several repositories, and prepare data for the controller.

### Service layer vs Repository layer

The layers have different jobs:

- **Repository layer:** Handles data access only. It uses the `DbContext` to query, add, update, and delete records. It should not decide business rules.
- **Service layer:** Handles business logic and coordinates repositories. It decides what an operation means for the application.
- **Controller:** Handles HTTP concerns such as routes, model binding, views, redirects, and status codes.

The usual flow is:

```text
Controller -> Service -> Repository -> DbContext -> Database
```

The service can also call more than one repository when one business operation needs data from several sources.

### Why use a service layer?

A service layer helps because it gives the application:

- **Thinner controllers:** Controllers do not become large blocks of business logic.
- **Reusable logic:** Several controllers or other services can use the same rules.
- **Easier testing:** Business rules can be tested separately from HTTP requests and database details.
- **Clear responsibilities:** Each layer has one main job.
- **Safer changes:** A database query can change in a repository without moving business rules into every controller.

### Example from this project: pass or fail

This project has student course results in `StuCrsRes`. A result has a `Grade`, and its related `Course` has a `MinDegree`.

The rule is:

```text
A student passes when Grade >= MinDegree.
```

This is business logic. It should not be repeated in a controller or view. A service can load the student through the repository and apply the pass/fail rule in one place. The `StudentCourseResult` operation can then use the service result when it builds the response.

Here is a short example using the project's model names:

```csharp
using MVC_Day02.Models;
using MVC_Day02.Repositories;

public interface IStudentService
{
	Student GetById(int id);
	bool HasPassed(StuCrsRes result);
}

public class StudentService : IStudentService
{
	private readonly IStudentRepository studentRepository;

	public StudentService(IStudentRepository studentRepository)
	{
		this.studentRepository = studentRepository;
	}

	public Student GetById(int id)
	{
		// The repository handles the database query.
		return studentRepository.GetById(id);
	}

	public bool HasPassed(StuCrsRes result)
	{
		// The service owns the business rule.
		return result.Course != null && result.Grade >= result.Course.MinDegree;
	}
}
```

Register the service with dependency injection in `Program.cs`:

```csharp
builder.Services.AddScoped<IStudentService, StudentService>();
```

Then a controller can receive `IStudentService` in its constructor and call `HasPassed` instead of comparing `Grade` and `MinDegree` itself. This keeps the controller focused on handling the request and keeps the pass/fail rule reusable and easy to test.
