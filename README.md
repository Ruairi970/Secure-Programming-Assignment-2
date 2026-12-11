# Secure Notes

Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), then run these commands from the repository root.

```sh
dotnet dev-certs https --trust
dotnet run
```

Open <https://localhost:7180>. For the assignment demo, sign in with username `student` and password `DemoPass123!`. The app stores notes in `notes.db` in the working directory, which must be writable.

If an HTTPS-only ingress terminates TLS and forwards traffic to the app over HTTP, set `Hosting__HttpsTerminatedAtProxy=true` and bind Kestrel to the ingress's backend port. Keep that backend inaccessible to clients outside the ingress. For the authenticated Codex Cloud preview on port 3000, run:

```sh
Hosting__HttpsTerminatedAtProxy=true dotnet run --no-launch-profile --urls http://0.0.0.0:3000
```
