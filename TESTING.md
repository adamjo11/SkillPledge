# SkillPledge – QA test checklist (Sprint 3)

Run the app in Visual Studio (F5) with the demo data. Mark every test ✅ (pass) or ❌ (fail). For every ❌, write a bug report (template at the bottom).

**Demo accounts** (local demo data only): `anna@skillpledge.test` and `ben@skillpledge.test`, password `Demo123!`.
Tip: use a normal window for Anna and a private window for Ben.

Tester: ______________ Date: ______________ Computer: ______________

## 1. Start and home page

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 1.1 | Press F5 on a computer with no SkillPledge database | App starts, database and demo data are created | |
| 1.2 | Open the home page | Live numbers: projects, open projects, pledges, hours | |
| 1.3 | Look at "Newest open projects" | Up to 3 open projects, newest first, no projects with a passed deadline | |
| 1.4 | Not logged in, look at the menu | Home, Projects, Privacy, Register, Login – no "My SkillPledge" | |

## 2. Register and log in (US1)

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 2.1 | Register with a new e-mail and `Test123!` | Logged in at once, menu shows "Hello, <e-mail>" | |
| 2.2 | Register again with the same e-mail | Error: the e-mail is already taken | |
| 2.3 | Register with the password `abc` | Error about the password rules | |
| 2.4 | Log in as Anna with a wrong password | "Invalid login attempt.", still logged out | |
| 2.5 | Log in as Anna with `Demo123!` | Logged in, "My SkillPledge" appears in the menu | |
| 2.6 | Click Logout | Logged out, Register and Login are back | |

## 3. Browse, search, filter and sort (US3, US7)

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 3.1 | Open Projects | Cards with title, status, owner, deadline, "X days left", skills, progress bar | |
| 3.2 | Search for `app` | Only projects with "app" in the title or description | |
| 3.3 | Search for `zzzz` | "No projects found" – no error | |
| 3.4 | Filter by skill "Marketing" | Only projects that need Marketing | |
| 3.5 | Sort by "Deadline soonest" | Earliest deadline first | |
| 3.6 | Sort by "Most pledges" | Project with the most pledges first | |
| 3.7 | Click ✕ next to Search | Search, filter and sort are reset | |
| 3.8 | Look at a project in its last week | "X days left" is orange | |
| 3.9 | Look at "Start-up legal check" (demo data) | "Deadline passed" in red | |

## 4. Create, edit and delete a project (US2, US4)

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 4.1 | Logged out, open `/Projects/Create` | Redirected to the login page | |
| 4.2 | As Anna, post a project with title, description, future deadline and 2 skills | Success message, project page opens, status Open | |
| 4.3 | Post a project with an empty title | Error under Title, nothing saved | |
| 4.4 | Post a project without any skill | "Choose at least one skill." | |
| 4.5 | Post a project with today or a past date as deadline | "The deadline must be in the future." | |
| 4.6 | As Anna, edit the project, change the title and set status to In progress | Success message, new title and badge shown | |
| 4.7 | Edit the project and move the deadline into the past | "The deadline cannot be moved into the past." | |
| 4.8 | As Ben, open `/Projects/Edit/<id of Anna's project>` | Access denied | |
| 4.9 | As Ben, open `/Projects/Delete/<id of Anna's project>` | Access denied | |
| 4.10 | As Anna, delete a project that has pledges | Confirmation page shows the number of pledges; after Yes the project and its pledges are gone | |

## 5. Pledges (US5, US6)

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 5.1 | As Ben, open Anna's open project and click "Offer your knowledge" | Form with only the skills the project needs | |
| 5.2 | Pledge a skill with 10 hours | Success message, pledge in the table, skill gets ✓, progress bar grows | |
| 5.3 | Pledge the same skill again | That skill is no longer in the list; forcing it gives "You have already offered this skill to this project." | |
| 5.4 | Pledge 0 or 201 hours | "Hours must be between 1 and 200." | |
| 5.5 | As Anna, open your own project | No "Offer your knowledge" button | |
| 5.6 | As Anna, open `/Pledges/Create?projectId=<own project id>` | Warning "You cannot pledge to your own project." | |
| 5.7 | Set a project to Completed, then as Ben open it | No pledge button, "does not accept pledges any more" | |
| 5.8 | As Ben, edit his demo project "Start-up legal check" (deadline passed) and set the status to Open. Then as Anna open it | No pledge button ("The deadline has passed…"); the URL `/Pledges/Create?projectId=<id>` gives a warning | |
| 5.9 | As Ben, click Withdraw on your pledge | Success message, pledge gone, progress bar shrinks | |
| 5.10 | As Ben, pledge every skill of a project, then click "Offer your knowledge" | Warning "You have already offered every skill this project needs." | |

## 6. My SkillPledge (US8)

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 6.1 | Logged out, open `/Dashboard` | Redirected to the login page | |
| 6.2 | As Anna, open My SkillPledge | Her projects with progress, deadline info and Edit link | |
| 6.3 | As Ben, open My SkillPledge | His pledges with project, skill, hours and total | |
| 6.4 | As Ben, withdraw a pledge on My SkillPledge | Back on My SkillPledge with a success message, totals updated | |

## 7. Extra features

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 7.1 | As a new user without pledges, open My SkillPledge | "Recommended for you" asks you to offer your knowledge once | |
| 7.2 | As Ben (pledged Marketing), open My SkillPledge after Anna posts an open project that needs Marketing | Anna's project appears under "Recommended for you" with "Matches your skills: Marketing" | |
| 7.3 | Open the home page | "Most wanted skills" shows up to 5 skills with the number of open projects that still need them | |
| 7.4 | Click a skill under "Most wanted skills" | Projects list filtered by that skill | |
| 7.5 | On a project page, click "Copy link" and paste it in a new tab | The same project page opens; the button showed "Link copied ✓" | |
| 7.6 | Click "WhatsApp" and "LinkedIn" | A new tab opens with the project link ready to share | |

## 8. Errors

| # | Steps | Expected result | ✅/❌ |
|---|---|---|---|
| 8.1 | Open `/Projects/Details/99999` | Friendly "Page not found" page with links | |
| 8.2 | Open `/this/does/not/exist` | Friendly "Page not found" page | |
| 8.3 | Open `/Projects/Details/abc` | "Page not found", no crash | |

---

## Bug report template

```text
Title:            <short description>
Test case:        <number, e.g. 5.3>
Found by / date:  <name> / <date>
Severity:         Critical / High / Medium / Low
Steps to reproduce:
1.
2.
3.
Expected result:
Actual result:
Screenshot:       <attach>
Status:           Open / Fixed / Retested
```
