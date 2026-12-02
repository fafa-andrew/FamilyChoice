# Project
Family Choice: online grocery ordering for customers in Ghana. Customers place and pay for orders online; packing, delivery and anything unusual is handled offline by the team. ASP.NET Core 9 MVC, EF Core on PostgreSQL (snake_case naming), Identity with int keys, Stateless for status changes. Solution: FamilyChoice.sln

Rules (workflow, layering, queries, code style, tests) are in ../CLAUDE.md. This file only holds facts about Family Choice.

Hosts:
- Admin: staff back office (Orders, Products, Payments, Customers). https://localhost:7067 (http 5120). Built on the Oxigin admin template; roles `root, sysadmin`.
- Website: the customer storefront (not built yet). https://localhost:7163 (http 5231).

## Agreed JavaScript exceptions
- Admin dashboard money-received chart: c3 (with d3) from Admin/wwwroot/libs, set up in Admin/wwwroot/js/pages/dashboard-chart.init.js using jQuery. The view only puts the server-calculated day labels and amounts in `data-` attributes; the script only draws them
- Website uses its own storefront design, not the admin template: Tailwind from its CDN (pinned version) with its theme config in Website/wwwroot/js/tailwind-config.js, colours and dark mode in Website/wwwroot/css/site.css. Pages are rendered on the server; search, category filters and sign-in are plain forms
- Website basket drawer: jQuery in Website/wwwroot/js/pages/cart.init.js opens and closes the drawer and submits cart forms asynchronously. Adding a product updates the basket count and shows a confirmation without opening the drawer. Razor renders basket content; prices, availability and totals are determined on the server. Cart forms retain antiforgery protection and fall back to the Cart page without JavaScript. The drawer supports Close, Escape, backdrop dismissal and keyboard focus management

## Commands (only when asked)
- Build: dotnet build FamilyChoice.sln
- Test: dotnet test FamilyChoice.sln --no-build (after building)
- Migrations: dotnet ef migrations add <Name> --project Infrastructure --startup-project Admin --output-dir Data/Migrations
- Run Admin: dotnet watch run --project Admin --launch-profile https
- Local Postgres runs in Docker (container `postgres`, database `familychoice`)

## Domain rules Claude can't infer
- Money is stored as whole pesewas in `long` (`…Pesewas` properties). Staff type prices in cedis; convert with `MoneyConverter`, display with `MoneyFormatter`
- Phone numbers are Ghana numbers stored as 233XXXXXXXXX; `PhoneNumberNormalizer` owns the 0 → 233 rule
- Pay first: the customer pays at the gateway, then `CheckoutService.CompleteAsync` creates the order (starting InProgress) and a Succeeded payment together. There is no unpaid order and no cash on delivery
- Status changes go only through the Stateless state machines (`OrderStateMachine`, `PaymentStateMachine`); `SetStatus` is internal. Refund is fired only by `PaymentService.MarkRefundedAsync`, never by staff through `OrderService.ChangeStatusAsync`
- "Open" orders are `Order.OpenStatuses` (InProgress, ReadyForDelivery, Delivered, RefundPending). Refunded orders don't count towards a customer's spend
- An order line is a frozen copy (name, unit, pack size, price). `ProductVariant.PackSize` is the size of one pack; `LineItem.Quantity` is how many packs. Notes belong to the whole cart/order, not to lines
- Variants that have been sold are marked unavailable, never deleted
