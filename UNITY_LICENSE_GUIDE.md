# Unity license setup for GitHub Actions

The Unity license is private account data. Do not commit a ULF file, Unity email, password, or serial into this repository, and do not paste them into a chat or issue.

## Unity Personal (free) license

1. Install Unity Hub and sign in to the Unity account that will own the license.
2. Open Unity Hub Preferences/Settings → Licenses → Add → Get a free Personal license and complete activation.
3. On Windows, the license file is normally at:
   C:\ProgramData\Unity\Unity_lic.ulf
4. Open this repository on GitHub and go to Settings → Secrets and variables → Actions → New repository secret.
5. Add these three repository secrets:
   - UNITY_LICENSE — the complete text from Unity_lic.ulf
   - UNITY_EMAIL — the email address for the Unity account
   - UNITY_PASSWORD — the Unity account password
6. Open Actions → Build Unity 3D Android APK → Run workflow.
7. When the run succeeds, download the Hill-Drive-India-3D-Android-APK artifact.

GameCI's current GitHub activation instructions list all three Personal-license secrets. The workflow checks that they exist without printing their values.

## Unity Pro / Professional license

Do not use the Personal-license setup above. Create the following secrets instead:
- UNITY_EMAIL
- UNITY_PASSWORD
- UNITY_SERIAL

The workflow accepts either the Personal-license set or the Professional-license set.

## Important

- The repository does not contain a license file and the secret is not configured automatically.
- Only the repository owner can add the private secret in GitHub Settings.
- Never send credentials or license contents to anyone helping with the project.
- If a build fails at the licensing step, check that the selected license type matches the secret set and that the Unity account has an available seat.
- The CI workflow uses Unity 6000.3.30f1 (Unity 6.3 LTS). Keep the local Editor and CI version aligned.
