using System.Threading.Tasks;
using ITKamianets.Engine.Account;
using ITKamianets.Engine.Shell;
using UnityEngine;

namespace Temnorid.Shell
{
    /// <summary>
    /// Turns a game on the engine into a Temnorid game. Call it on the game's ShellConfig before any scene loads:
    /// <code>
    /// ShellConfig.Current = TemnoridShell.Configure(new ShellConfig { Title = "Temnorid Arena", ... });
    /// </code>
    /// It signs players in to the Lords project (so a lord is the same person in every game), keeps their name the lord's name,
    /// and words the sign-in screen for Lords.
    /// </summary>
    public static class TemnoridShell
    {
        /// <summary>The Lords Firebase project. Public web configuration: access is decided by the Firestore rules.</summary>
        public const string ApiKey = "AIzaSyDwqmZvJj599VIRrgQ6CCXKHSmwzqEeG7o";
        public const string ProjectId = "temnorid-arena";

        /// <summary>The Lords gold, for games that want the house colour.</summary>
        public static readonly Color Gold = new Color(0.894f, 0.655f, 0.29f);

        public const string AccountHint = " with the same Google account as in Lords, or continue as a guest.";

        /// <summary>Sets the Temnorid account, identity and wording on <paramref name="config"/> and returns it.</summary>
        public static ShellConfig Configure(ShellConfig config = null)
        {
            config ??= new ShellConfig();
            GameAccount.Config = FirebaseConfig.Create(ApiKey, ProjectId);
            ShellIdentity.Source = TemnoridLord.FetchAsync;
            config.AccountHint = AccountHint;
            if (config.Title == "Game") config.Title = "Temnorid";
            return config;
        }
    }

    /// <summary>The player's lord in Lords, as the shell sees it.</summary>
    public static class TemnoridLord
    {
        /// <summary>The class of the player's lord in Lords (<c>warrior</c>, <c>mage</c>...), once read; null before that, for a guest or offline.</summary>
        public static string ClassId => ShellIdentity.ClassId;

        /// <summary>Reads the lord's name and class for <see cref="ShellIdentity"/>.</summary>
        public static async Task<ShellIdentityInfo> FetchAsync()
        {
            var classId = await LordProfile.GetClassAsync();
            var name = await LordProfile.GetNameAsync();
            return new ShellIdentityInfo { Name = name, ClassId = classId };
        }
    }
}
