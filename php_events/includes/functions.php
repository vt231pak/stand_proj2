<?php
session_start();
require_once 'config/database.php';

// Перевірка авторизації
function isLoggedIn() {
    return isset($_SESSION['user_id']);
}

// Перевірка прав адміністратора
function isAdmin() {
    return isset($_SESSION['is_admin']) && $_SESSION['is_admin'] === true;
}

// Отримання даних користувача
function getCurrentUser() {
    global $pdo;
    if (isLoggedIn()) {
        $stmt = $pdo->prepare("SELECT * FROM users WHERE id = ?");
        $stmt->execute([$_SESSION['user_id']]);
        return $stmt->fetch();
    }
    return null;
}
?>
