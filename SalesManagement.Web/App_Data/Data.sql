INSERT INTO [System].[Groups]([Name], [Roles], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) 
VALUES('SYSTEM', 'GROUP,GROUP_MANAGER,USER', 1, GETDATE(), 0, GETDATE(), 0);

INSERT INTO [System].[Users]([UserName], [Password], [Actived], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy])
VALUES('SYSTEM', 'BwAAACAAAALKAAAACTRO0WZhyJ++8Z9eM4Pwbg4r92Vnr51NyujNtctDp8cOYGU28Rgvtrr3', 1, GETDATE(), 0, GETDATE(), 0);

INSERT INTO [System].[Profiles]([Id], [FirstName], [LastName], [Position]) VALUES (1, N'Nguyễn', N'Hữu Được', N'Quản trị hệ thống');

INSERT INTO [System].[UsersInGroups] VALUES(1, 1);

/*
GROUP,GROUP_MANAGER,USER,CUSTOMER_MANAGER,EMPLOYEE_MANAGER,VENDOR_MANAGER,ADDRESS_MANAGER,WAREHOUSE_MANAGER,ACCOUNTING_MANAGER,PRODUCT_CATEGORY_MANAGER,PRODUCT_MANAGER
*/

SET IDENTITY_INSERT [Accounting].[Accounts] ON 
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (1, N'111', N'Tiền mặt', 0, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (2, N'1111', N'Tiền Việt Nam', 1, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (3, N'1112', N'Ngoại tệ', 1, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (4, N'112', N'Tiền gửi Ngân hàng', 0, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (5, N'1121', N'Tiền Việt Nam', 4, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (6, N'1122', N'Ngoại tệ', 4, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (7, N'121', N'Chứng khoán kinh doanh', 0, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (8, N'1211', N'Cổ phiếu', 7, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (9, N'1212', N'Trái phiếu', 7, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (10, N'128', N'Đầu tư nắm giữ đến ngày đáo hạn', 0, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (11, N'1281', N'Tiền gửi có kỳ hạn', 10, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (12, N'1288', N'Các khoản đầu tư khác nắm giữ đến ngày đáo hạn', 10, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (13, N'131', N'Phải thu của khách hàng', 0, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (14, N'133', N'Thuế GTGT được khấu trừ', 0, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (15, N'1331', N'Thuế GTGT được khấu trừ của hàng hoá, dịch vụ', 14, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (16, N'1332', N'Thuế GTGT được khấu trừ của TSCĐ', 14, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (17, N'136', N'Phải thu nội bộ', 0, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (18, N'1361', N'Vốn kinh doanh ở đơn vị trực thuộc', 17, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (19, N'1368', N'Phải thu nội bộ khác', 17, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (20, N'138', N'Phải thu khác', 0, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (21, N'1381', N'Tài sản thiếu chờ xử lý', 20, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (22, N'1386', N'Cầm cố, thế chấp, ký quỹ, ký cược', 20, 1, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0, CAST(N'2018-11-03T21:04:22.280' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (23, N'1388', N'Phải thu khác', 20, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (24, N'141', N'Tạm ứng', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (25, N'151', N'Hàng mua đang đi đường', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (26, N'152', N'Nguyên liệu, vật liệu', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (27, N'153', N'Công cụ, dụng cụ', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (28, N'154', N'Chi phí sản xuất, kinh doanh dở dang', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (29, N'155', N'Thành phẩm', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (30, N'156', N'Hàng hoá', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (31, N'157', N'Hàng gửi đi bán', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (32, N'211', N'Tài sản cố định', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (33, N'2111', N'TSCĐ hữu hình', 32, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (34, N'2112', N'TSCĐ thuê tài chính', 32, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (35, N'2113', N'TSCĐ vô hình', 32, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (36, N'214', N'Hao mòn tài sản cố định', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (37, N'2141', N'Hao mòn TSCĐ hữu hình', 36, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (38, N'2142', N'Hao mòn TSCĐ thuê tài chính', 36, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (39, N'2143', N'Hao mòn TSCĐ vô hình', 36, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (40, N'2147', N'Hao mòn bất động sản đầu tư', 36, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (41, N'217', N'Bất động sản đầu tư', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (42, N'228', N'Đầu tư góp vốn vào đơn vị khác', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (43, N'229', N'Dự phòng tổn thất tài sản', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (44, N'2291', N'Dự phòng giảm giá chứng khoán kinh doanh', 43, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (45, N'2292', N'Dự phòng tổn thất đầu tư vào đơn vị khác', 43, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (46, N'2293', N'Dự phòng phải thu khó đòi', 43, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (47, N'2294', N'Dự phòng giảm giá hàng tồn kho', 43, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (48, N'241', N'Xây dựng cơ bản dở dang', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (49, N'2411', N'Mua sắm TSCĐ', 48, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (50, N'2412', N'Xây dựng cơ bản', 48, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (51, N'2413', N'Sửa chữa lớn TSCĐ', 48, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (52, N'242', N'Chi phí trả trước', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (53, N'331', N'Phải trả cho người bán', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (54, N'333', N'Thuế và các khoản phải nộp Nhà nước', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (55, N'3331', N'Thuế giá trị gia tăng phải nộp', 54, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (56, N'33311', N'Thuế GTGT đầu ra', 55, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (57, N'33312', N'Thuế GTGT hàng nhập khẩu', 55, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (58, N'3332', N'Thuế tiêu thụ đặc biệt', 54, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (59, N'3333', N'Thuế xuất, nhập khẩu', 54, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (60, N'3334', N'Thuế thu nhập doanh nghiệp', 54, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (61, N'3335', N'Thuế thu nhập cá nhân', 54, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (62, N'3336', N'Thuế tài nguyên', 54, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (63, N'3337', N'Thuế nhà đất, tiền thuê đất', 54, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (64, N'3338', N'Thuế bảo vệ môi trường và các loại thuế khác', 54, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (65, N'33381', N'Thuế bảo vệ môi trường', 64, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (66, N'33382', N'Các loại thuế khác', 64, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (67, N'3339', N'Phí, lệ phí và các khoản phải nộp khác', 54, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (68, N'334', N'Phải trả người lao động', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (69, N'335', N'Chi phí phải trả', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (70, N'336', N'Phải trả nội bộ', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (71, N'338', N'Phải trả, phải nộp khác', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (72, N'3381', N'Tài sản thừa chờ giải quyết', 71, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (73, N'3382', N'Kinh phí công đoàn', 71, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (74, N'3383', N'Bảo hiểm xã hội', 71, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (75, N'3384', N'Bảo hiểm y tế', 71, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (76, N'3385', N'Bảo hiểm thất nghiệp', 71, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (77, N'3386', N'Nhận ký quỹ, ký cược', 71, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (78, N'3387', N'Doanh thu chưa thực hiện', 71, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (79, N'3388', N'Phải trả, phải nộp khác', 71, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (80, N'341', N'Vay và nợ thuê tài chính', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (81, N'3411', N'Các khoản đi vay', 80, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (82, N'3412', N'Nợ thuê tài chính', 80, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (83, N'352', N'Dự phòng phải trả', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (84, N'3521', N'Dự phòng bảo hành sản phẩm hàng hoá', 83, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (85, N'3522', N'Dự phòng bảo hành công trình xây dựng', 83, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (86, N'3523', N'Dự phòng tái cơ cấu doanh nghiệp', 83, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (87, N'3524', N'Dự phòng phải trả khác', 83, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (88, N'353', N'Quỹ khen thưởng phúc lợi', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (89, N'3531', N'Quỹ khen thưởng', 88, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (90, N'3532', N'Quỹ phúc lợi', 88, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (91, N'3533', N'Quỹ phúc lợi đã hình thành TSCĐ', 88, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (92, N'3534', N'Quỹ thưởng ban quản lý điều hành công ty', 88, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (93, N'356', N'Quỹ phát triển khoa học và công nghệ', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (94, N'3561', N'Quỹ phát triển khoa học và công nghệ', 93, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (95, N'3562', N'Quỹ phát triển khoa học và công nghệ đã hình thành TSCĐ', 93, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (96, N'411', N'Vốn đầu tư của chủ sở hữu', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (97, N'4111', N'Vốn góp của chủ sở hữu', 96, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (98, N'41111', N'Cố phiếu phổ thông có quyền biểu quyết', 97, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (99, N'41112', N'Cổ phiếu ưu đãi', 97, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (100, N'4112', N'Thặng dư vốn cổ phần', 96, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (101, N'4118', N'Vốn khác', 96, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (102, N'413', N'Chênh lệch tỷ giá hối đoái', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (103, N'418', N'Các quỹ thuộc vốn chủ sở hữu', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (104, N'419', N'Cổ phiếu', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (105, N'421', N'Lợi nhuận sau thuế chưa phân phối', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (106, N'4211', N'Lợi nhuận sau thuế chưa phân phối năm trước', 105, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (107, N'4212', N'Lợi nhuận sau thuế chưa phân phối năm nay', 105, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (108, N'511', N'Doanh thu bán hàng và cung cấp dịch vụ', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (109, N'5111', N'Doanh thu bán hàng hoá', 108, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (110, N'5112', N'Doanh thu bán các thành phẩm', 108, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (111, N'5113', N'Doanh thu cung cấp dịch vụ', 108, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (112, N'5118', N'Doanh thu khác', 108, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (113, N'515', N'Doanh thu hoạt động tài chính', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (114, N'611', N'Mua hàng', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (115, N'631', N'Giá thành sản xuất', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (116, N'632', N'Giá vốn hàng bán', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (117, N'635', N'Chi phí tài chính', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (118, N'642', N'Chi phí quản lý kinh doanh', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (119, N'6421', N'Chi phí bán hàng', 118, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (120, N'6422', N'Chi phí quản lý doanh nghiệp', 118, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (121, N'711', N'Thu nhập khác', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (122, N'811', N'Chi phí khác', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (123, N'821', N'Chi phí thuế thu nhập doanh nghiệp', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
INSERT [Accounting].[Accounts] ([Id], [Code], [Title], [ParentId], [IsSystem], [CreatedAt], [CreatedBy], [UpdatedAt], [UpdatedBy]) VALUES (124, N'911', N'Xác định kết quả kinh doanh', 0, 1, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0, CAST(N'2018-11-10T00:00:00.000' AS DateTime), 0)
GO
SET IDENTITY_INSERT [Accounting].[Accounts] OFF
GO