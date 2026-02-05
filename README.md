# PlatformDemo Test Task

## TEST TASK TO COMPLETE

- Share a link to a new GitHub repository with **recruiting@logicimtech.com**.  
- The GitHub repository name is: `platform_demo_024`.  
- The repository will contain a single .NET solution and this `README.md` file.  

---

## .NET Solution

**Solution Name:** `PlatformDemo`  

It will contain **2 projects**:

### 1. .NET 8 Class Library (`PlatformDemo.Data`)

- One Entity Framework `DbContext` using **LocalDB**, including:
  - A set of **ServicePlans**
  - A set of **Timesheets**
- **ServicePlan class**
  - Properties: `Id`, `DateOfPurchase`
- **Timesheet class**
  - Properties: `Id`, `ServicePlanId`, `StartDateTime`, `EndDateTime`, `Description`
- Relationship: A ServicePlan can have **0 or more Timesheets**

---

### 2. ASP.NET Core 8 Web App (`PlatformDemo.Web`)

- References the class library
- Builds a page that shows:
  - List of ServicePlans
  - Date of purchase
  - Number of Timesheets
- Requirements:
  - Each ServicePlan must appear on **a single line**
  - ServicePlans with **0 Timesheets** must still appear
- Seed sample data:
  - **10–15 ServicePlans**
  - **0–5 Timesheets per ServicePlan**
  - Use realistic dates for purchase and timesheets

---

## Additional Instructions

- Copy the content of this task description into the `README.md` file.  
- Document your code with proper comments.  
- Make it your own — add something **special** to the final solution to express your capabilities (visual or functional).  
- If you encounter unspecified details, use your judgment and **explain your decisions in code comments**.
