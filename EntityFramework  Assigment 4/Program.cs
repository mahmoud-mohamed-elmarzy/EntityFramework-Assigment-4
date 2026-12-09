using EntityFramework__Assigment_4.Data;
using EntityFramework__Assigment_4.Enums;
using EntityFramework__Assigment_4.models;
using Microsoft.EntityFrameworkCore;


using var context = new BankDbContext();
context.Database.Migrate();

while (true)
{
    Console.Clear();
    Console.WriteLine("======");
    Console.WriteLine("National Bank");
    Console.WriteLine("Management");
    Console.WriteLine("========================================");
    Console.WriteLine("1) Add a new Customer");
    Console.WriteLine("2) Open a new Account for a Customer");
    Console.WriteLine("3) Update Account Status (Active / Closed)");
    Console.WriteLine("4) Remove an Account from a Customer");
    Console.WriteLine("5) List all Customers (with accounts)");
    Console.WriteLine("0) Exit");
    Console.WriteLine("========================================");
    Console.Write("Enter choice: ");

    string? choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1":
            AddNewCustomer(context);
            PauseAndReturn();
            break;
        case "2":
            OpenNewAccount(context);
            PauseAndReturn();
            break;
        case "3":
            UpdateAccountStatus(context);
            PauseAndReturn();
            break;
        case "4":
            RemoveAccountFromCustomer(context);
            PauseAndReturn();
            break;
        case "5":
            ListAllCustomersWithAccounts(context);
            PauseAndReturn();
            break;
        case "0":
            Console.WriteLine("Exiting application. Goodbye!");
            return;
        default:
            Console.WriteLine("Invalid choice. Please enter a number from 0 to 5.");
            PauseAndReturn();
            break;
    }
}

static void PauseAndReturn()
{
    Console.WriteLine("\nPress any key to return to the menu...");
    Console.ReadKey(intercept: true);
}

static void AddNewCustomer(BankDbContext context)
{
    Console.WriteLine("\nAdd New Customer");

    string fullName = ReadNonEmptyString("Full Name        : ");
    string nationalId = ReadNonEmptyString("National ID      : ");
    DateOnly dob = ReadDateOnly("Date of Birth (yyyy-MM-dd): ");
    string email = ReadNonEmptyString("Email            : ");
    string phone = ReadNonEmptyString("Phone            : ");
    string address = ReadNonEmptyString("Address          : ");

    Console.WriteLine("Customer Type:");
    Console.WriteLine("1) Individual");
    Console.WriteLine("2) Business");
    int typeChoice = ReadIntInRange("Choice: ", 1, 2);
    CustomerType customerType = (CustomerType)typeChoice;

    try
    {
        var customer = new Customer
        {
            FullName = fullName,
            NationalId = nationalId,
            DateOfBirth = dob,
            Email = email,
            PhoneNumber = phone,
            Address = address,
            CustomerType = customerType
        };

        context.Customers.Add(customer);
        context.SaveChanges();

        Console.WriteLine($"Customer created successfully. CustomerId = {customer.Id}");
    }
    catch (DbUpdateException ex)
    {
        Console.WriteLine($"Could not save customer (possibly duplicate National ID): {ex.GetBaseException().Message}");
    }
}

static void OpenNewAccount(BankDbContext context)
{
    Console.WriteLine("\nOpen New Account");

    string accountNumber = ReadNonEmptyString("Account Number: ");

    Console.WriteLine("Account Type:");
    Console.WriteLine("1) Savings");
    Console.WriteLine("2) Current");
    Console.WriteLine("3) Business");
    AccountType accountType = (AccountType)ReadIntInRange("Choice: ", 1, 3);

    string branchCode = ReadNonEmptyString("Branch Code   : ");
    int customerId = ReadInt("Customer Id   : ");

    Console.WriteLine("Ownership Role:");
    Console.WriteLine("1) Primary");
    Console.WriteLine("2) CoHolder");
    OwnershipType ownershipType = (OwnershipType)ReadIntInRange("Choice: ", 1, 2);

    Console.WriteLine($"Validating branch '{branchCode}' and customer #{customerId}...");

    bool branchExists = context.Branches.Any(b => b.Code == branchCode);
    if (!branchExists)
    {
        Console.WriteLine($"Branch '{branchCode}' does not exist.");
        return;
    }

    bool customerExists = context.Customers.Any(c => c.Id == customerId);
    if (!customerExists)
    {
        Console.WriteLine($"Customer #{customerId} does not exist.");
        return;
    }

    var account = context.Accounts.Find(accountNumber);
    if (account is null)
    {
        account = new Account
        {
            AccountNumber = accountNumber,
            AccountType = accountType,
            CurrentBalance = 0m,
            OpeningDate = DateTime.UtcNow,
            BranchCode = branchCode
        };
        context.Accounts.Add(account);
    }

    bool alreadyLinked = context.CustomerAccounts.Any(ca => ca.CustomerId == customerId && ca.AccountNumber == accountNumber);
    if (alreadyLinked)
    {
        Console.WriteLine($"Customer #{customerId} is already linked to account '{accountNumber}'.");
        return;
    }

    var link = new CustomerAccount
    {
        CustomerId = customerId,
        AccountNumber = accountNumber,
        OwnershipType = ownershipType,
        OwnershipStartDate = DateTime.UtcNow,
        AccountStatus = AccountStatus.Active
    };

    context.CustomerAccounts.Add(link);
    context.SaveChanges();

    Console.WriteLine($"Account '{accountNumber}' created and linked to customer {customerId} as {ownershipType} owner.");
}

static void UpdateAccountStatus(BankDbContext context)
{
    Console.WriteLine("\nUpdate Account Status");

    string accountNumber = ReadNonEmptyString("Account Number: ");
    int customerId = ReadInt("Customer Id   : ");

    var link = context.CustomerAccounts.Find(customerId, accountNumber);
    if (link is null)
    {
        Console.WriteLine($"No ownership record found for Customer #{customerId} and Account '{accountNumber}'.");
        return;
    }

    Console.WriteLine("New Status:");
    Console.WriteLine("1) Active");
    Console.WriteLine("2) Closed");
    int statusChoice = ReadIntInRange("Choice: ", 1, 2);

    link.AccountStatus = (AccountStatus)statusChoice;
    context.SaveChanges();

    Console.WriteLine($"Status updated to {link.AccountStatus}.");
}

static void RemoveAccountFromCustomer(BankDbContext context)
{
    Console.WriteLine("\nRemove Account From Customer");

    string accountNumber = ReadNonEmptyString("Account Number: ");
    int customerId = ReadInt("Customer Id   : ");

    var link = context.CustomerAccounts.Find(customerId, accountNumber);
    if (link is null)
    {
        Console.WriteLine($"No ownership record found for Customer #{customerId} and Account '{accountNumber}'.");
        return;
    }

    context.CustomerAccounts.Remove(link);
    context.SaveChanges();
    Console.WriteLine("Ownership link deleted.");

    int remainingOwners = context.CustomerAccounts.Count(ca => ca.AccountNumber == accountNumber);
    if (remainingOwners == 0)
    {
        var account = context.Accounts.Find(accountNumber);
        if (account is not null)
        {
            context.Accounts.Remove(account);
            context.SaveChanges();
            Console.WriteLine("That was the last owner");
            Console.WriteLine($"account '{accountNumber}' was also removed.");
        }
    }
}

static void ListAllCustomersWithAccounts(BankDbContext context)
{
    Console.WriteLine("\nAll Customers");

    var customers = context.Customers
        .Include(c => c.CustomerAccounts)
            .ThenInclude(ca => ca.Account)
        .OrderBy(c => c.Id)
        .ToList();

    if (customers.Count == 0)
    {
        Console.WriteLine("No customers found.");
        return;
    }

    foreach (var customer in customers)
    {
        Console.WriteLine($"#{customer.Id} {customer.FullName} ({customer.CustomerType})");

        if (customer.CustomerAccounts.Count == 0)
        {
            Console.WriteLine("  (no accounts)");
        }
        else
        {
            foreach (var ca in customer.CustomerAccounts)
            {
                Console.WriteLine($"  {ca.AccountNumber} {ca.Account.AccountType} Balance: {ca.Account.CurrentBalance:N2} {ca.OwnershipType} {ca.AccountStatus}");
            }
        }
    }
}

// ---------------- Safe Input Helpers ----------------
static string ReadNonEmptyString(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Trim();
        if (!string.IsNullOrWhiteSpace(input))
            return input;

        Console.WriteLine("Input cannot be empty. Please try again.");
    }
}

static int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int value))
            return value;

        Console.WriteLine("Invalid number. Please enter a valid integer.");
    }
}

static int ReadIntInRange(string prompt, int min, int max)
{
    while (true)
    {
        int value = ReadInt(prompt);
        if (value >= min && value <= max)
            return value;

        Console.WriteLine($"Please enter a choice between {min} and {max}.");
    }
}

static DateOnly ReadDateOnly(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Trim();
        if (DateOnly.TryParseExact(input, "yyyy-MM-dd", out DateOnly date))
            return date;

        Console.WriteLine("Invalid date format. Please use yyyy-MM-dd (e.g., 2000-01-25).");
    }
}