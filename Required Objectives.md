**Required Objectives**

1. Users must log in to access the system

   1. They do so by typing a username and password into a form, and pressing the submit button to send the values to the backend.

      1. The username is checked against the value stored in the database.
      2. The password is checked against the passwordHash stored in the database.
         - (As storing plaintext passwords is insecure. The password.Hash('password') function uses a salt to produce a unique hash each time, but VerifyHashedPassword(user, storedHashedPassword, PasswordInput) can perform the same hashing process to check if the password is correct and output true or false.)
      3. If both comparisons return true, authenticate the user and allow them access to the platform (to levels corresponding to what roles they have been assigned)
      4. If either username or password is false, reset the page and prompt the user to try again.
      5. If no username or password is entered, tell the user that this is an invalid input, preventing a submission.

   2. Pages not requiring authentication: The log-in page
      - Edit: And the privacy policy page

2. Users can input their shopping list into the platform.
   
   1. They do by choosing items from a drop down list showing both the item, and the size/quantity in which it is sold, after which the user can input both how many of the items they have in stock and the number of items they need to buy.
   
 

3. Users can open a procurement request page.

   1. The procurement request page is available through the ProcurementRequest controller.
   2. The page is displayed by the procurement request view when the ProcurementRequest route is accessed.

4. The system represents procurement items.

   1. Each item has an ID and name.
   2. Each item belongs to an item type that describes the specific item.
   3. Each item belongs to an item category that describes the general category.
   4. An item can be associated with one or more suppliers.
   5. An item can store a best-before date and an expiry date.
   6. An item stores its measure value and unit of measure.
   7. An item stores a price.
   8. The system calculates the price per unit of measure from the item price and measure value.
   9. No price per unit of measure is calculated when the measure value is zero or negative.

5. The system supports the categorisation of items.

   1. An item type stores a name for the specific type of item.
   2. An item category stores a name for the general category of item.

6. The system supports procurement orders.

   1. An order has an ID.
   2. An order stores a date.
   3. An order contains a list of order lines.
   4. An order stores a total value and a tax value.
   5. Each order line selects an item.
   6. Each order line stores the quantity of that item being ordered.

7. The system models suppliers.

   1. A supplier has an ID and name.
   2. A supplier stores contact information.
   3. A supplier stores a web address.
   4. A supplier can operate at one or more sites.

8. The system stores supplier contact information.

   1. Contact information contains an email address.
   2. Contact information contains a phone number.

9. The system models supplier delivery addresses and locations.

   1. An address can contain up to three lines of address text.
   2. An address stores a postcode and country.
   3. A site has an ID and name.
   4. A site stores an address.
   5. A site stores a list of operational times.

10. The system models site operating hours.

   1. Operational time stores an opening time and a closing time.
   2. A weekday time stores a day of the week.
   3. A weekday time stores a time value.

11. The system models deliveries.

   1. A delivery has an ID and date.
   2. A delivery can be associated with a supplier.
   3. A delivery contains a list of items.
   4. A delivery stores a total value and a tax value.

12. The system models delivery routes.

   1. A route has an ID.
   2. A route stores a starting address.
   3. A route stores a list of sites as stops.
   4. A route stores an ending address.

13. The system uses a database to support user authentication.

   1. The database connection is created using a configured MySQL connection string.
   2. The system uses Dapper to retrieve authentication credentials from the Users database table.
   3. The username and password hash are selected from the database for comparison during login.
   4. The database connection factory is registered as a scoped service.
   5. If the configured database connection string is missing or empty, the application displays an invalid configuration error rather than attempting to use an unspecified database.

14. Successful log-ins create an authenticated user session.

   1. The system creates a claims-based identity using cookie authentication.
   2. The user's ID, username, email address, and role ID are stored as claims in the authenticated session.
   3. The authenticated user is signed in with the ASP.NET Core authentication system.
   4. After successful authentication, the user is redirected to the home page.

15. The system restricts access to authenticated pages.

   1. The home page requires an authenticated user.
   2. An unauthenticated user is redirected to the login process before they can access the home page.
   3. The login page is available to users who have not authenticated.
   4. The privacy policy page is available without authentication.
   5. The error page is available without authentication.

16. The system protects login submissions.

   1. Login POST requests are protected against cross-site request forgery.
   2. Username and password fields are required and produce validation messages when empty.
   3. Invalid model input is sent to the application error page.
   4. An invalid username or password produces the message "Invalid username or password.".

17. The system presents a consistent application layout.

   1. Application pages use a shared layout.
   2. The layout provides navigation to the home page and privacy policy page.
   3. The layout includes Bootstrap and jQuery assets.
   4. The layout includes a shared footer containing the application name and a link to the privacy policy.

18. The system provides automated tests for authentication support.

   1. A test verifies that a password hash does not contain the plaintext password.
   2. A test verifies that a password is accepted when it matches its stored hash.
   3. A test verifies that an incorrect password is rejected.
   4. A test verifies that a database connection uses the configured default database name.
   5. A test verifies that an exception is raised when the default database connection string is missing.
**Desired Objectives**

1. New users must register to use the system:

   1. The new user must complete a registration form in which they enter their username, forename, surname, and email address

