------------------------------------------------------------
-- 1. Lấy thông tin tất cả các loại tài nguyên trong game
------------------------------------------------------------
SELECT 'Item' AS ResourceType, ItemId AS ResourceId, Name, Price, Category
FROM Item
UNION ALL
SELECT 'Vehicle', VehicleId, Name, Price, 'Vehicle'
FROM Vehicle;

------------------------------------------------------------
-- 2. Lấy thông tin tất cả người chơi theo từng chế độ chơi
-- @GameModeName là tham số truyền từ API
------------------------------------------------------------
SELECT p.*
FROM Player p
JOIN GameMode gm ON p.GameModeId = gm.GameModeId
WHERE gm.Name = @GameModeName;

------------------------------------------------------------
-- 3. Lấy tất cả các vũ khí có giá trị trên 100 điểm kinh nghiệm
------------------------------------------------------------
SELECT *
FROM Item
WHERE Category = N'Vũ khí'
  AND Price > 100;

------------------------------------------------------------
-- 4. Lấy thông tin các item người chơi có thể mua theo XP hiện tại
------------------------------------------------------------
SELECT i.*
FROM Item i
JOIN Player p ON p.PlayerId = @PlayerId
WHERE i.Price <= p.ExperiencePoint;

------------------------------------------------------------
-- 5. Lấy thông tin các item có tên chứa 'kim cương' và giá dưới 500
------------------------------------------------------------
SELECT *
FROM Item
WHERE Name LIKE N'%kim cương%'
  AND Price < 500;

------------------------------------------------------------
-- 6. Lấy tất cả giao dịch của một người chơi cụ thể (mới nhất -> cũ nhất)
------------------------------------------------------------
SELECT th.*, i.Name AS ItemName, v.Name AS VehicleName
FROM TransactionHistory th
LEFT JOIN Item i ON th.ItemId = i.ItemId
LEFT JOIN Vehicle v ON th.VehicleId = v.VehicleId
WHERE th.PlayerId = @PlayerId
ORDER BY th.CreatedAt DESC;

------------------------------------------------------------
-- 7. Thêm thông tin một item mới
------------------------------------------------------------
INSERT INTO Item (Name, Description, ImageUrl, Price, Category)
VALUES (@Name, @Description, @ImageUrl, @Price, @Category);

------------------------------------------------------------
-- 8. Cập nhật mật khẩu của người chơi
------------------------------------------------------------
UPDATE Player
SET Password = @NewPassword
WHERE PlayerId = @PlayerId;

------------------------------------------------------------
-- 9. Lấy danh sách các item được mua nhiều nhất
------------------------------------------------------------
SELECT i.ItemId, i.Name, COUNT(th.ItemId) AS PurchaseCount
FROM TransactionHistory th
JOIN Item i ON th.ItemId = i.ItemId
GROUP BY i.ItemId, i.Name
ORDER BY PurchaseCount DESC;

------------------------------------------------------------
-- 10. Lấy danh sách tất cả người chơi và số lần họ đã mua hàng
------------------------------------------------------------
SELECT p.PlayerId, p.Email, COUNT(th.TransactionId) AS TotalPurchases
FROM Player p
LEFT JOIN TransactionHistory th ON p.PlayerId = th.PlayerId
GROUP BY p.PlayerId, p.Email
ORDER BY TotalPurchases DESC;
