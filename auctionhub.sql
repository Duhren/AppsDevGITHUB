-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Dec 17, 2026 at 04:15 PM
-- Server version: 10.11.16-MariaDB
-- PHP Version: 8.5.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `auctionhub`
--

-- --------------------------------------------------------

--
-- Table structure for table `bids`
--

CREATE TABLE `bids` (
  `bid_id` int(11) NOT NULL,
  `item_id` int(11) NOT NULL,
  `bidder_id` int(11) NOT NULL,
  `amount` decimal(10,2) NOT NULL,
  `bid_time` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `bids`
--

INSERT INTO `bids` (`bid_id`, `item_id`, `bidder_id`, `amount`, `bid_time`) VALUES
(1, 2, 2, 1000.00, '2026-10-28 11:22:37'),
(2, 3, 2, 101.00, '2026-10-28 11:24:32'),
(3, 3, 3, 102.00, '2026-10-28 11:27:37'),
(4, 2, 3, 1001.00, '2026-10-28 11:58:36'),
(5, 2, 2, 1002.00, '2026-10-28 11:59:08'),
(6, 4, 2, 2.00, '2026-10-28 12:04:20'),
(7, 5, 2, 1.00, '2026-10-28 12:47:42'),
(8, 6, 4, 500.00, '2026-12-01 16:15:58'),
(9, 7, 2, 10000.00, '2026-12-01 16:18:34'),
(10, 6, 5, 6769420.00, '2026-12-01 16:19:38'),
(11, 9, 1, 850.00, '2026-12-15 16:26:21'),
(12, 11, 9, 1501.00, '2026-12-16 00:18:02'),
(13, 11, 10, 1502.00, '2026-12-16 00:19:13');

-- --------------------------------------------------------

--
-- Table structure for table `categories`
--

CREATE TABLE `categories` (
  `category_id` int(11) NOT NULL,
  `name` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `categories`
--

INSERT INTO `categories` (`category_id`, `name`) VALUES
(4, 'Books'),
(2, 'Clothing'),
(3, 'Collectibles'),
(1, 'Electronics'),
(5, 'Home & Furniture'),
(7, 'Others'),
(6, 'Toys & Hobbies');

-- --------------------------------------------------------

--
-- Table structure for table `items`
--

CREATE TABLE `items` (
  `item_id` int(11) NOT NULL,
  `seller_id` int(11) NOT NULL,
  `category_id` int(11) NOT NULL,
  `title` varchar(150) NOT NULL,
  `description` text NOT NULL,
  `image_path` varchar(255) DEFAULT NULL,
  `starting_price` decimal(10,2) NOT NULL,
  `current_price` decimal(10,2) NOT NULL,
  `end_time` datetime NOT NULL,
  `payment_method` enum('COD','Meet-up') NOT NULL,
  `location` varchar(100) NOT NULL DEFAULT '',
  `status` enum('open','closed','completed') NOT NULL DEFAULT 'open',
  `winner_id` int(11) DEFAULT NULL,
  `created_at` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `items`
--

INSERT INTO `items` (`item_id`, `seller_id`, `category_id`, `title`, `description`, `image_path`, `starting_price`, `current_price`, `end_time`, `payment_method`, `location`, `status`, `winner_id`, `created_at`) VALUES
(2, 1, 2, 'Mouse Pad', 'DOODODOO', 'uploads/a68d8dead665764e.png', 1000.00, 1002.00, '2026-10-29 12:21:00', 'COD', '', 'completed', 2, '2026-10-28 11:20:41'),
(3, 1, 4, 'testing', 'test1', 'uploads/7f1341508d4ec15c.jpg', 100.00, 102.00, '2026-10-28 11:35:00', 'COD', '', 'closed', 3, '2026-10-28 11:24:13'),
(4, 1, 4, 'test', 'asdasdsa', 'uploads/34898f539d622f9a.jpg', 1.00, 2.00, '2026-10-28 12:09:00', 'COD', '', 'completed', 2, '2026-10-28 12:03:32'),
(5, 1, 2, 'testitem3', 'asdad', 'uploads/22f3770a2c8b7991.jpg', 1.00, 1.00, '2026-10-28 12:53:00', 'COD', 'canduman', 'completed', 2, '2026-10-28 12:47:26'),
(6, 2, 7, 'LOUIE GEE', 'my baby boy', 'uploads/d74ad691724c1453.png', 100.00, 6769420.00, '2026-12-08 03:58:00', 'COD', 'apas lahug', 'closed', 5, '2026-12-01 15:59:10'),
(7, 5, 7, 'Kalbo', 'Desuyooo', 'uploads/12b68b29f6539bcb.png', 69.00, 10000.00, '2026-12-03 16:22:00', 'COD', 'Liloan', 'closed', 2, '2026-12-01 16:18:04'),
(9, 2, 3, 'Hot Wheels', 'Car', 'uploads/6aff9aa1e69fc9ad.png', 850.00, 850.00, '2026-12-15 18:23:00', 'COD', 'Cebu', 'closed', 1, '2026-12-15 16:24:48'),
(10, 2, 2, 'Test Item', 'fgggg', 'uploads/7c28a9963ed40afa.png', 120.00, 120.00, '2026-12-15 21:23:00', 'Meet-up', 'canduman', 'closed', NULL, '2026-12-15 21:17:25'),
(11, 8, 6, 'CellphoneS', 'Phone', 'uploads/81e4ed823fe00af3.png', 1500.00, 1502.00, '2026-12-16 00:23:00', 'Meet-up', 'canduman', 'completed', 10, '2026-12-16 00:07:18');

-- --------------------------------------------------------

--
-- Table structure for table `ratings`
--

CREATE TABLE `ratings` (
  `rating_id` int(11) NOT NULL,
  `transaction_id` int(11) NOT NULL,
  `rater_id` int(11) NOT NULL,
  `rated_id` int(11) NOT NULL,
  `stars` tinyint(4) NOT NULL,
  `comment` varchar(255) DEFAULT NULL,
  `created_at` datetime NOT NULL DEFAULT current_timestamp()
) ;

--
-- Dumping data for table `ratings`
--

INSERT INTO `ratings` (`rating_id`, `transaction_id`, `rater_id`, `rated_id`, `stars`, `comment`, `created_at`) VALUES
(1, 4, 2, 1, 5, NULL, '2026-12-15 15:58:35'),
(2, 2, 1, 2, 5, 'goods', '2026-12-15 16:27:55'),
(3, 8, 10, 8, 5, 'thanks', '2026-12-16 00:43:45');

-- --------------------------------------------------------

--
-- Table structure for table `reports`
--

CREATE TABLE `reports` (
  `report_id` int(11) NOT NULL,
  `reporter_id` int(11) NOT NULL,
  `reported_user_id` int(11) NOT NULL,
  `reason` varchar(255) NOT NULL,
  `status` enum('pending','reviewed','dismissed') NOT NULL DEFAULT 'pending',
  `created_at` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `reports`
--

INSERT INTO `reports` (`report_id`, `reporter_id`, `reported_user_id`, `reason`, `status`, `created_at`) VALUES
(1, 2, 1, 'Non-completion (item #9): DID NOT SHOW UP', 'reviewed', '2026-12-16 00:50:01');

-- --------------------------------------------------------

--
-- Table structure for table `transactions`
--

CREATE TABLE `transactions` (
  `transaction_id` int(11) NOT NULL,
  `item_id` int(11) NOT NULL,
  `seller_id` int(11) NOT NULL,
  `buyer_id` int(11) NOT NULL,
  `final_price` decimal(10,2) NOT NULL,
  `payment_method` enum('COD','Meet-up') NOT NULL,
  `seller_confirmed` tinyint(1) NOT NULL DEFAULT 0,
  `buyer_confirmed` tinyint(1) NOT NULL DEFAULT 0,
  `status` enum('pending','completed','not_completed') NOT NULL DEFAULT 'pending',
  `created_at` datetime NOT NULL DEFAULT current_timestamp(),
  `completed_at` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `transactions`
--

INSERT INTO `transactions` (`transaction_id`, `item_id`, `seller_id`, `buyer_id`, `final_price`, `payment_method`, `seller_confirmed`, `buyer_confirmed`, `status`, `created_at`, `completed_at`) VALUES
(1, 3, 1, 3, 102.00, 'COD', 0, 1, 'pending', '2026-10-28 11:57:19', NULL),
(2, 4, 1, 2, 2.00, 'COD', 1, 1, 'completed', '2026-10-28 12:09:00', '2026-12-15 16:27:15'),
(3, 5, 1, 2, 1.00, 'COD', 1, 1, 'completed', '2026-10-28 12:53:01', '2026-10-28 12:53:33'),
(4, 2, 1, 2, 1002.00, 'COD', 1, 1, 'completed', '2026-10-30 19:24:48', '2026-12-15 15:58:29'),
(5, 6, 2, 5, 6769420.00, 'COD', 0, 0, 'pending', '2026-12-10 10:53:09', NULL),
(6, 7, 5, 2, 10000.00, 'COD', 0, 0, 'pending', '2026-12-10 10:53:09', NULL),
(7, 9, 2, 1, 850.00, 'COD', 0, 0, 'not_completed', '2026-12-15 21:16:13', NULL),
(8, 11, 8, 10, 1502.00, 'Meet-up', 1, 1, 'completed', '2026-12-16 00:23:24', '2026-12-16 00:43:28');

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `user_id` int(11) NOT NULL,
  `full_name` varchar(100) NOT NULL,
  `username` varchar(50) NOT NULL,
  `email` varchar(100) NOT NULL,
  `contact_number` varchar(20) NOT NULL,
  `password_hash` varchar(255) NOT NULL,
  `role` enum('user','admin') NOT NULL DEFAULT 'user',
  `status` enum('active','banned') NOT NULL DEFAULT 'active',
  `terms_accepted_at` datetime NOT NULL,
  `created_at` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`user_id`, `full_name`, `username`, `email`, `contact_number`, `password_hash`, `role`, `status`, `terms_accepted_at`, `created_at`) VALUES
(1, 'Mc Larren Canillo', 'mclarrencanillo', 'mclarrencanillo@gmail.com', '09948510144', '$2y$12$grV7YvEjf6Yv.et9ms/Am.XIGKRV52ZGaUgIByjU8lGbgoC6RhHDS', 'user', 'banned', '2026-10-28 10:51:18', '2026-10-28 10:51:18'),
(2, 'Testaccount12', 'testaccount', 'testaccount@gmail.com', '09999894174', '$2y$12$TvJsXdv64KcDUsMK5avE1e3/G0cPUIZ.0CnN8u6qh11YVQEYAZa7O', 'user', 'active', '2026-10-28 11:21:59', '2026-10-28 11:21:59'),
(3, 'testaccount2', 'testaccount2', 'testaccount2@gmail.com', '091214124', '$2y$12$yA32tWjkwukzmNWpBYvhjOqALxMPH/FjkLrMwmYzwugwHWW5cFssi', 'user', 'active', '2026-10-28 11:27:21', '2026-10-28 11:27:21'),
(4, 'Mark Julian Reyes', 'XxdavetheslarkxX', 'markjulianreyes26@gmail.com', '09567014019', '$2y$12$aL7l5DXJNjxa88C8B4RdgOxpON9RAolDQiZ5Ld/VHUJ1m5D1DnpQm', 'user', 'active', '2026-12-01 16:13:30', '2026-12-01 16:13:30'),
(5, 'Lester Statham', 'Desuyo', 'calonialouiegee@gmail.com', '09542485138', '$2y$12$g5/gPB82KpI6ToShnYdvvuIMnaxTiczHq6Ye3Wox9g873fZ3hLqDa', 'user', 'active', '2026-12-01 16:15:25', '2026-12-01 16:15:25'),
(6, 'admin', 'admin', 'admin@admin.com', '09999894174', '$2y$12$FcRaf1TFUZyEOg30i8ZwCu0a9Y0Rd5irug3E6VT.eeA5AAU2XcRCa', 'admin', 'active', '2026-12-14 21:45:09', '2026-12-14 21:45:09'),
(7, 'duhren espante', 'duhren', 'duhren@gmail.com', '0934534545', '$2y$12$Ep7vx6bNEzhgH6ekAxUJ5O/8hj3hq6nISTTu2dcGbeqG2/BMHS6o6', 'user', 'banned', '2026-12-14 21:59:55', '2026-12-14 21:59:55'),
(8, 'seller account', 'selleraccount', 'selleraccount@gmail.com', '099999999', '$2y$12$6QqSXFGjPZdGVb2F.g5pFuCryQBZCJ6wfA9nAiDWgOpeLeIcDgqgG', 'user', 'active', '2026-12-15 21:58:43', '2026-12-15 21:58:43'),
(9, 'bidder account', 'bidderaccount', 'bidderaccount@gmail.com', '09999999999', '$2y$12$PQd7nfh/wHULb3F6PHKasOovKpuoSWTaHs7J1avf0cByDcslJ/H0y', 'user', 'active', '2026-12-15 21:59:50', '2026-12-15 21:59:50'),
(10, 'bidderaccount2', 'bidderaccount2', 'bidderaccount2@gmail.com', '099999999', '$2y$12$4SGIvEyDSuFh8lw92hemh.xvZ0f7ILEOmncwnug3fzCkS6Pee9te6', 'user', 'active', '2026-12-15 22:05:19', '2026-12-15 22:05:19'),
(11, 'selleraccount12', 'selleraccount12', 'selleraccount12@gmail.com', '0999999999', '$2y$12$Yh/qDoOvOIyAlM4M1N8KIui9vuQqjFZn9eTGzy8nzp71l7GI1J.3u', 'user', 'active', '2026-12-15 23:54:45', '2026-12-15 23:54:45');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `bids`
--
ALTER TABLE `bids`
  ADD PRIMARY KEY (`bid_id`),
  ADD KEY `item_id` (`item_id`),
  ADD KEY `bidder_id` (`bidder_id`);

--
-- Indexes for table `categories`
--
ALTER TABLE `categories`
  ADD PRIMARY KEY (`category_id`),
  ADD UNIQUE KEY `name` (`name`);

--
-- Indexes for table `items`
--
ALTER TABLE `items`
  ADD PRIMARY KEY (`item_id`),
  ADD KEY `seller_id` (`seller_id`),
  ADD KEY `category_id` (`category_id`),
  ADD KEY `winner_id` (`winner_id`);

--
-- Indexes for table `ratings`
--
ALTER TABLE `ratings`
  ADD PRIMARY KEY (`rating_id`),
  ADD UNIQUE KEY `one_rating_per_person` (`transaction_id`,`rater_id`),
  ADD KEY `rater_id` (`rater_id`),
  ADD KEY `rated_id` (`rated_id`);

--
-- Indexes for table `reports`
--
ALTER TABLE `reports`
  ADD PRIMARY KEY (`report_id`),
  ADD KEY `reporter_id` (`reporter_id`),
  ADD KEY `reported_user_id` (`reported_user_id`);

--
-- Indexes for table `transactions`
--
ALTER TABLE `transactions`
  ADD PRIMARY KEY (`transaction_id`),
  ADD UNIQUE KEY `item_id` (`item_id`),
  ADD KEY `seller_id` (`seller_id`),
  ADD KEY `buyer_id` (`buyer_id`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`user_id`),
  ADD UNIQUE KEY `username` (`username`),
  ADD UNIQUE KEY `email` (`email`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `bids`
--
ALTER TABLE `bids`
  MODIFY `bid_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=14;

--
-- AUTO_INCREMENT for table `categories`
--
ALTER TABLE `categories`
  MODIFY `category_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT for table `items`
--
ALTER TABLE `items`
  MODIFY `item_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=12;

--
-- AUTO_INCREMENT for table `ratings`
--
ALTER TABLE `ratings`
  MODIFY `rating_id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `reports`
--
ALTER TABLE `reports`
  MODIFY `report_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT for table `transactions`
--
ALTER TABLE `transactions`
  MODIFY `transaction_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `user_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=12;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `bids`
--
ALTER TABLE `bids`
  ADD CONSTRAINT `bids_ibfk_1` FOREIGN KEY (`item_id`) REFERENCES `items` (`item_id`),
  ADD CONSTRAINT `bids_ibfk_2` FOREIGN KEY (`bidder_id`) REFERENCES `users` (`user_id`);

--
-- Constraints for table `items`
--
ALTER TABLE `items`
  ADD CONSTRAINT `items_ibfk_1` FOREIGN KEY (`seller_id`) REFERENCES `users` (`user_id`),
  ADD CONSTRAINT `items_ibfk_2` FOREIGN KEY (`category_id`) REFERENCES `categories` (`category_id`),
  ADD CONSTRAINT `items_ibfk_3` FOREIGN KEY (`winner_id`) REFERENCES `users` (`user_id`);

--
-- Constraints for table `ratings`
--
ALTER TABLE `ratings`
  ADD CONSTRAINT `ratings_ibfk_1` FOREIGN KEY (`transaction_id`) REFERENCES `transactions` (`transaction_id`),
  ADD CONSTRAINT `ratings_ibfk_2` FOREIGN KEY (`rater_id`) REFERENCES `users` (`user_id`),
  ADD CONSTRAINT `ratings_ibfk_3` FOREIGN KEY (`rated_id`) REFERENCES `users` (`user_id`);

--
-- Constraints for table `reports`
--
ALTER TABLE `reports`
  ADD CONSTRAINT `reports_ibfk_1` FOREIGN KEY (`reporter_id`) REFERENCES `users` (`user_id`),
  ADD CONSTRAINT `reports_ibfk_2` FOREIGN KEY (`reported_user_id`) REFERENCES `users` (`user_id`);

--
-- Constraints for table `transactions`
--
ALTER TABLE `transactions`
  ADD CONSTRAINT `transactions_ibfk_1` FOREIGN KEY (`item_id`) REFERENCES `items` (`item_id`),
  ADD CONSTRAINT `transactions_ibfk_2` FOREIGN KEY (`seller_id`) REFERENCES `users` (`user_id`),
  ADD CONSTRAINT `transactions_ibfk_3` FOREIGN KEY (`buyer_id`) REFERENCES `users` (`user_id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
