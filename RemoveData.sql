DELETE FROM [System].[UsersInGroups] WHERE UserId NOT IN (1,3)
GO
DELETE FROM [System].[Groups] WHERE Id NOT IN (1,2)
GO
DELETE FROM [System].[Users] WHERE Id NOT IN (1,3)
GO
DELETE FROM [Accounting].[Accounts] WHERE IsSystem = 0
GO
DELETE FROM [Accounting].[JournalBook]
GO
DELETE FROM [Accounting].[Payments]
GO
DELETE FROM [Category].[People] WHERE [Type] != 3
GO
--DELETE FROM [Category].[PriceLists]
GO
--DELETE FROM [Category].[PriceListsItems]
GO
DELETE FROM [Category].[Warehouses]
GO
DELETE FROM [System].[Audits]
GO
DELETE FROM [System].[Profiles] WHERE Id NOT IN (1,3)
GO
DELETE FROM [Warehouse].[Stock]
GO
DELETE FROM [Warehouse].[Vouchers]
GO
DELETE FROM [Warehouse].[VoucherItems]