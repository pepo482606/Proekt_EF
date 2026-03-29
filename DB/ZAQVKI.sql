ALTER TABLE rooms MODIFY COLUMN type ENUM('single', 'double', 'studio', 'apartment', 'Luxe');
UPDATE rooms
SET type = 'Luxe', room_number = 507, price_per_night = 270
WHERE hotel_id = (SELECT hotel_id FROM hotels WHERE name = 'Grand Hotel Sofia')
  AND room_number = 102;


INSERT  INTO rooms (room_number, type, price_per_night, hotel_id)
VALUES (307, 'Luxe', 260, 2 );
INSERT INTO reservations(guest_id, check_in, check_out)
VALUES (7, '2026-03-22', '2026-03-29');



SELECT g.first_name, g.last_name, r.check_in, r.check_out
FROM reservations r
JOIN guests g ON r.guest_id = g.guest_id;



SELECT 
    h.name AS hotel_name,
    COUNT(r.room_id) AS total_rooms,
    AVG(r.price_per_night) AS avg_price
FROM hotels h
JOIN rooms r ON h.hotel_id = r.hotel_id
GROUP BY h.name;


 SELECT h.name, h.city
FROM hotels h
WHERE EXISTS (
    SELECT r.hotel_id
    FROM rooms r
    WHERE r.hotel_id = h.hotel_id
    GROUP BY r.hotel_id
    HAVING COUNT(r.room_id) >= 3
);


   SELECT 
    g.first_name,
    g.last_name,
    r.check_in,
    r.check_out,
    DATEDIFF(r.check_out, r.check_in) AS nights,
    SUM(rm.price_per_night * DATEDIFF(r.check_out, r.check_in)) AS total_price
FROM reservations r
JOIN guests g ON r.guest_id = g.guest_id
JOIN reservation_rooms rr ON r.reservation_id = rr.reservation_id
JOIN rooms rm ON rr.room_id = rm.room_id
GROUP BY 
    r.reservation_id,
    g.first_name,
    g.last_name,
    r.check_in,
    r.check_out
ORDER BY total_price DESC
LIMIT 7;


SELECT 
    h.city,
    h.name AS hotel_name,
    h.stars AS rating,
    COUNT(DISTINCT r.reservation_id) AS total_reservations
FROM hotels h
LEFT JOIN rooms ro ON h.hotel_id = ro.hotel_id
LEFT JOIN reservation_rooms rr ON ro.room_id = rr.room_id
LEFT JOIN reservations r ON rr.reservation_id = r.reservation_id
GROUP BY h.hotel_id, h.city, h.name, h.stars
ORDER BY h.city, h.stars DESC;



  SELECT
    h.name AS hotel_name,
    r.room_number, 
    r.type, 
    r.price_per_night
    
FROM rooms r
JOIN hotels h ON r.hotel_id = h.hotel_id
ORDER BY 
    CASE type
        WHEN 'apartment' THEN 1
        WHEN 'studio' THEN 2
        WHEN 'double' THEN 3
        WHEN 'single' THEN 4
        ELSE 5
    END,
    price_per_night DESC;



SELECT 
    h.name AS hotel_name,
    g.first_name,
    g.last_name,
    r.check_in,
    r.check_out,
    DATEDIFF(r.check_out, r.check_in) AS nights,
    SUM(rm.price_per_night * DATEDIFF(r.check_out, r.check_in)) AS total_price
FROM reservations r
JOIN guests g ON r.guest_id = g.guest_id
JOIN reservation_rooms rr ON r.reservation_id = rr.reservation_id
JOIN rooms rm ON rr.room_id = rm.room_id
JOIN hotels h ON rm.hotel_id = h.hotel_id
WHERE r.check_in >= '2026-02-01' AND r.check_out <= '2026-3-31'
GROUP BY 
    r.reservation_id,
    h.name,
    g.first_name,
    g.last_name,
    r.check_in,
    r.check_out
HAVING total_price > 200  
ORDER BY total_price DESC;


SELECT
    h.hotel_id,
    h.name AS hotel_name,
    g.first_name,
    g.last_name,
    g.phone,
    g.email,
    rm.room_number,
    rm.type AS room_type,
    r.check_in,
    r.check_out,
    DATEDIFF(r.check_out, r.check_in) AS nights,
    rm.price_per_night * DATEDIFF(r.check_out, r.check_in) AS total_price
FROM reservations r
JOIN guests g ON r.guest_id = g.guest_id
JOIN reservation_rooms rr ON r.reservation_id = rr.reservation_id
JOIN rooms rm ON rr.room_id = rm.room_id
JOIN hotels h ON rm.hotel_id = h.hotel_id
ORDER BY h.hotel_id;
    

