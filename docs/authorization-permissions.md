# W3-07: Authorization Check

## Permission Table

T = Tested in browser
C = Confirmed from controller code
Pending = Not yet tested

| Page / Action | Admin | Librarian | Borrower | Visitor |
|---|---|---|---|---|
| Home / Index | Allowed (C) | Allowed (C) | Allowed (C) | Allowed (T) |
| Home / Privacy | Allowed (C) | Allowed (C) | Allowed (C) | Allowed (T) |
| Account / Login | Allowed (C) | Allowed (C) | Allowed (C) | Allowed (T) |
| Account / Register | Allowed (C) | Allowed (C) | Allowed (C) | Allowed (T) |
| Books / Index | Allowed (T) | Allowed (T) | Allowed (T) | Login (T) |
| Books / Details | Allowed (T) | Allowed (T) | Allowed (T) | Login (T) |
| Books / Create | Allowed (T) | Allowed (T) | Denied (T) | Login (T) |
| Books / Edit | Allowed (T) | Allowed (T) | Denied (T) | Login (T) |
| Authors / Index | Allowed (T) | Allowed (T) | Denied (T) | Login (T) |
| Authors / Create | Allowed (T) | Allowed (T) | Denied (T) | Login (T) |
| Authors / Edit | Allowed (T) | Allowed (T) | Denied (T) | Login (T) |
| Categories / Index | Allowed (T) | Allowed (T) | Denied (T) | Login (T) |
| Categories / Create | Allowed (T) | Allowed (T) | Denied (T) | Login (T) |
| Categories / Edit | Allowed (T) | Allowed (T) | Denied (T) | Login (T) |
| Stock / Adjust | Allowed (T) | Allowed (T) | Denied (T) | Login (T) |
| Loans / Issue | Allowed (T) | Allowed (T) | Denied (T) | Login (T) |
| Loans / Active | Allowed (T) | Allowed (T) | Denied (T) | Login (T) |
| Loans / Overdue | Allowed (T) | Allowed (T) | Denied (T) | Login (T) |
| Loans / Mine | Denied (T) | Denied (T) | Allowed (T) | Login (T) |
| Users / Index | Allowed (T) | Denied (T) | Denied (T) | Login (T) |
| Users / CreateLibrarian | Allowed (T) | Denied (T) | Denied (T) | Login (T) |

## POST Permission Table

C = Confirmed from controller code, not tested with POST requests.

| POST Action | Admin | Librarian | Borrower | Visitor |
|---|---|---|---|---|
| Account / Register | Allowed (C) | Allowed (C) | Allowed (C) | Allowed (C) |
| Account / Login | Allowed (C) | Allowed (C) | Allowed (C) | Allowed (C) |
| Account / Logout | Allowed (C) | Allowed (C) | Allowed (C) | Allowed (C) |
| Books / Create | Allowed (C) | Allowed (C) | Denied (C) | Login (C) |
| Books / Edit | Allowed (C) | Allowed (C) | Denied (C) | Login (C) |
| Authors / Create | Allowed (C) | Allowed (C) | Denied (C) | Login (C) |
| Authors / Edit | Allowed (C) | Allowed (C) | Denied (C) | Login (C) |
| Authors / Delete | Allowed (C) | Allowed (C) | Denied (C) | Login (C) |
| Categories / Create | Allowed (C) | Allowed (C) | Denied (C) | Login (C) |
| Categories / Edit | Allowed (C) | Allowed (C) | Denied (C) | Login (C) |
| Categories / Delete | Allowed (C) | Allowed (C) | Denied (C) | Login (C) |
| Stock / Adjust | Allowed (C) | Allowed (C) | Denied (C) | Login (C) |
| Loans / Issue | Allowed (C) | Allowed (C) | Denied (C) | Login (C) |
| Loans / Return | Allowed (C) | Allowed (C) | Denied (C) | Login (C) |
| Users / CreateLibrarian | Allowed (C) | Denied (C) | Denied (C) | Login (C) |
| Users / ChangeRole | Allowed (C) | Denied (C) | Denied (C) | Login (C) |
| Users / Deactivate | Allowed (C) | Denied (C) | Denied (C) | Login (C) |
| Culture / Set | Allowed (C) | Allowed (C) | Allowed (C) | Allowed (C) |

## POST Antiforgery Review

The following POST actions were checked in controller code.

| Controller | POST Actions | Antiforgery |
|---|---|---|
| Account | Register, Login, Logout | Present |
| Books | Create, Edit | Present |
| Authors | Create, Edit, Delete | Present |
| Categories | Create, Edit, Delete | Present |
| Stock | Adjust | Present |
| Loans | Issue, Return | Present |
| Users | CreateLibrarian, ChangeRole, Deactivate | Present |
| Culture | Set | Present |

## Notes

- Admin and Librarian can manage books and loans.
- Borrowers can view their own loans.
- User management is restricted to Admin.
- Visitors are redirected to Login when accessing protected pages.
- Public pages are accessible without authentication.
- No unauthorized access was observed during completed browser tests.
- All documented protected GET pages were tested with all four roles.
- Public pages were tested as visitors; access for authenticated roles was confirmed from controller code.
- POST authorization was reviewed in controller code but not tested separately for every role.
- POST antiforgery attributes were reviewed in code, not tested with forged requests.