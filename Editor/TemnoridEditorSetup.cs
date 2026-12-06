using System;
using System.IO;
using ITKamianets.Engine.Shell.Editor;
using UnityEditor;

namespace Temnorid.Shell.Editor
{
    /// <summary>Temnorid machines keep the Google Desktop OAuth client file at <c>~/.temnorid/google-oauth-desktop.json</c>.</summary>
    [InitializeOnLoad]
    static class TemnoridEditorSetup
    {
        static TemnoridEditorSetup()
        {
            ShellSceneKit.OauthSourcePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".temnorid", "google-oauth-desktop.json");
        }
    }
}
