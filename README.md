# temnorid-shell

What makes a game on the [IT Kamianets 3D Engine](https://3d.itkamianets.com) a Temnorid game. The engine packages know nothing about Temnorid or Lords; this package adds:

- **Account:** `GameAccount.Config` set to the Lords Firebase project (`temnorid-arena`), so a lord signs in to the same account in every game. The Google Desktop client comes from `Assets/Resources/account-oauth.json` as before.
- **Identity:** `ShellIdentity.Source` reads the lord's name and class from Lords (`LordProfile`, `users/{uid}/progress/lords`). The player's name is the lord's name and is not edited in the game; `TemnoridLord.ClassId` gives the class.
- **Wording:** the sign-in screen says it is the same Google account as in Lords.
- **Editor:** `ShellSceneKit` copies the OAuth file from `~/.temnorid/google-oauth-desktop.json`.

### Use

```csharp
[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
static void Configure()
{
    ShellConfig.Current = TemnoridShell.Configure(new ShellConfig
    {
        Title = "Temnorid Arena",
        GameId = "arena",
        Accent = new Color(1f, 0.82f, 0.3f),
    });
}
```

Install next to the engine packages:

```json
"com.webartwork.temnorid-shell": "https://github.com/WebArtWork/temnorid-shell.git#v0.1.0"
```

### Status

v0.1.0: moved out of `3d-unity-account` (Lords project, `LordProfile`) and `3d-unity-shell` (lord name sync, Lords wording, OAuth path).
