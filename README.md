# SME Budgeting and Cash Flow

A Windows desktop app that helps small business owners record income and expenses and keep track of a monthly budget.

## Features
- Splash screen with a database connection
- Registration and login with hashed passwords
- Business profile with starting balance and monthly budget limit
- Income and expense entry
- Dashboard with current balance, monthly totals, budget bar and warnings
- Recent transactions and this month's spending by category

## Tools
Visual Basic (Windows Forms, .NET), MySQL 8, MySql.Data, BCrypt.Net-Next, dotenv.net

## Setup
1. Clone the repository and open it in Visual Studio.
2. In MySQL Workbench, run `create_tables.sql`. **Warning:** it deletes any existing `sme_budget` database.
3. Copy `.env.example` to `.env` and fill in `DB_SERVER`, `DB_PORT`, `DB_NAME`, `DB_USER` and `DB_PASSWORD`. Do not commit `.env`.
4. Build and run the project.

## How to use
Register, log in, complete the business profile, then add income and expenses from the dashboard.

![Splash](PROJECT%20SCREENSHOOTS/splash%20form.png)
![Login](PROJECT%20SCREENSHOOTS/login.png)
![Register](PROJECT%20SCREENSHOOTS/create%20account.png)
![Profile](PROJECT%20SCREENSHOOTS/profile.png)
![Dashboard](PROJECT%20SCREENSHOOTS/dashboard%20or%20main.png)
## Planning files
- `variables.txt`
- `control_structures.txt`
- `data_structures_functions.txt`
