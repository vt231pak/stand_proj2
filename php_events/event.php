<?php
require_once 'includes/functions.php';

// Отримання даних про захід
$event_id = $_GET['id'] ?? 0;
$stmt = $pdo->prepare("
    SELECT events.*, categories.name as category_name,
           users.username as creator_name,
           (SELECT COUNT(*) FROM event_participants WHERE event_id = events.id) as current_participants
    FROM events 
    LEFT JOIN categories ON events.category_id = categories.id
    LEFT JOIN users ON events.created_by = users.id
    WHERE events.id = ?
");
$stmt->execute([$event_id]);
$event = $stmt->fetch();

if (!$event) {
    header('Location: index.php');
    exit();
}

// Перевірка чи користувач вже зареєстрований на цей захід
$isRegistered = false;
if (isLoggedIn()) {
    $stmt = $pdo->prepare("SELECT id FROM event_participants WHERE event_id = ? AND user_id = ?");
    $stmt->execute([$event_id, $_SESSION['user_id']]);
    $isRegistered = $stmt->rowCount() > 0;
}

// Обробка реєстрації на захід
$error = '';
$success = '';
if ($_SERVER['REQUEST_METHOD'] === 'POST' && isLoggedIn()) {
    if (isset($_POST['register'])) {
        // Перевірка чи є вільні місця
        if ($event['max_participants'] && $event['current_participants'] >= $event['max_participants']) {
            $error = 'На жаль, всі місця вже зайняті';
        } else {
            try {
                $stmt = $pdo->prepare("INSERT INTO event_participants (event_id, user_id) VALUES (?, ?)");
                $stmt->execute([$event_id, $_SESSION['user_id']]);
                $success = 'Ви успішно зареєструвались на захід!';
                $isRegistered = true;
            } catch(PDOException $e) {
                $error = 'Помилка при реєстрації. Спробуйте пізніше.';
            }
        }
    } elseif (isset($_POST['unregister'])) {
        try {
            $stmt = $pdo->prepare("DELETE FROM event_participants WHERE event_id = ? AND user_id = ?");
            $stmt->execute([$event_id, $_SESSION['user_id']]);
            $success = 'Ви скасували свою реєстрацію';
            $isRegistered = false;
        } catch(PDOException $e) {
            $error = 'Помилка при скасуванні реєстрації. Спробуйте пізніше.';
        }
    }
}

// Отримання списку зареєстрованих учасників
$stmt = $pdo->prepare("
    SELECT users.username 
    FROM event_participants 
    JOIN users ON event_participants.user_id = users.id 
    WHERE event_id = ?
");
$stmt->execute([$event_id]);
$participants = $stmt->fetchAll();
?>

<!DOCTYPE html>
<html lang="uk">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title><?php echo htmlspecialchars($event['title']); ?></title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body>
    <div class="container mt-5">
        <?php if ($error): ?>
            <div class="alert alert-danger"><?php echo $error; ?></div>
        <?php endif; ?>
        
        <?php if ($success): ?>
            <div class="alert alert-success"><?php echo $success; ?></div>
        <?php endif; ?>

        <div class="card">
            <div class="card-body">
                <h1 class="card-title"><?php echo htmlspecialchars($event['title']); ?></h1>
                
                <div class="row mt-4">
                    <div class="col-md-8">
                        <p class="lead"><?php echo nl2br(htmlspecialchars($event['description'])); ?></p>
                        
                        <h5>Деталі заходу:</h5>
                        <ul class="list-unstyled">
                            <li><strong>Категорія:</strong> <?php echo htmlspecialchars($event['category_name']); ?></li>
                            <li><strong>Дата та час:</strong> <?php echo date('d.m.Y H:i', strtotime($event['event_date'])); ?></li>
                            <li><strong>Місце проведення:</strong> <?php echo htmlspecialchars($event['location']); ?></li>
                            <?php if ($event['age_restriction']): ?>
                                <li><strong>Вікове обмеження:</strong> <?php echo $event['age_restriction']; ?>+</li>
                            <?php endif; ?>
                            <?php if ($event['max_participants']): ?>
                                <li><strong>Учасники:</strong> <?php echo $event['current_participants']; ?> / <?php echo $event['max_participants']; ?></li>
                            <?php endif; ?>
                            <li><strong>Організатор:</strong> <?php echo htmlspecialchars($event['creator_name']); ?></li>
                        </ul>
                        
                        <?php if (isLoggedIn()): ?>
                            <form method="POST" class="mt-4">
                                <?php if (!$isRegistered): ?>
                                    <button type="submit" name="register" class="btn btn-primary" 
                                            <?php if ($event['max_participants'] && $event['current_participants'] >= $event['max_participants']) echo 'disabled'; ?>>
                                        Зареєструватися
                                    </button>
                                <?php else: ?>
                                    <button type="submit" name="unregister" class="btn btn-danger">
                                        Скасувати реєстрацію
                                    </button>
                                <?php endif; ?>
                            </form>
                        <?php else: ?>
                            <p class="mt-4">
                                <a href="login.php" class="btn btn-primary">Увійдіть, щоб зареєструватися</a>
                            </p>
                        <?php endif; ?>
                    </div>
                    
                    <div class="col-md-4">
                        <h5>Зареєстровані учасники:</h5>
                        <ul class="list-group">
                            <?php foreach ($participants as $participant): ?>
                                <li class="list-group-item"><?php echo htmlspecialchars($participant['username']); ?></li>
                            <?php endforeach; ?>
                        </ul>
                    </div>
                </div>
            </div>
        </div>
        
        <div class="mt-4">
            <a href="index.php" class="btn btn-secondary">Назад до списку заходів</a>
            <?php if (isAdmin()): ?>
                <a href="edit_event.php?id=<?php echo $event_id; ?>" class="btn btn-warning">Редагувати</a>
                <a href="delete_event.php?id=<?php echo $event_id; ?>" class="btn btn-danger" 
                   onclick="return confirm('Ви впевнені, що хочете видалити цей захід?')">Видалити</a>
            <?php endif; ?>
        </div>
    </div>
</body>
</html>
