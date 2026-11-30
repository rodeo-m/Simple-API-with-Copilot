# Debugging with GitHub Copilot

> Fill this in with YOUR actual Copilot sessions (prompts + what it suggested).
> Reviewers look for evidence that Copilot was used to debug. Below are the
> issues that were found and fixed in this project; replace the "Prompt" lines
> with what you really typed into Copilot Chat.

| # | Problem | Copilot prompt used | Fix applied |
|---|---------|---------------------|-------------|
| 1 | Duplicate emails were accepted on create/update | "Why can two users have the same email in my POST /users endpoint?" | Added `EmailInUse` check in `UserService`, returns 409 Conflict |
| 2 | Invalid data (empty name, bad email, age 500) was stored | "Add validation so only valid user data is processed" | Added DataAnnotations on `UserRequest` + `TryValidate`, returns 400 |
| 3 | Unknown ids caused errors / wrong status codes | "GET/PUT/DELETE on a missing id throws an exception, how do I return 404?" | Endpoints return `Results.NotFound` |
| 4 | Unhandled exceptions leaked stack traces | "How do I return a clean JSON error for unhandled exceptions in ASP.NET Core?" | Added `ErrorHandlingMiddleware` |
| 5 | Race conditions on id generation / uniqueness | "Is my in-memory user list thread-safe?" | Switched to `ConcurrentDictionary` + lock |
