<?php
require_once 'includes/functions.php';

// Отримання заходів на найближчий тиждень
$stmt = $pdo->prepare("
    SELECT events.*, categories.name as category_name,
           (SELECT COUNT(*) FROM event_participants WHERE event_id = events.id) as current_participants
    FROM events 
    LEFT JOIN categories ON events.category_id = categories.id
    WHERE event_date BETWEEN NOW() AND DATE_ADD(NOW(), INTERVAL 7 DAY)
    ORDER BY event_date ASC
");
$stmt->execute();
$upcoming_events = $stmt->fetchAll();

// Отримання заходів на поточний місяць
$stmt = $pdo->prepare("
    SELECT events.*, categories.name as category_name,
           (SELECT COUNT(*) FROM event_participants WHERE event_id = events.id) as current_participants
    FROM events 
    LEFT JOIN categories ON events.category_id = categories.id
    WHERE event_date BETWEEN DATE_FORMAT(NOW() ,'%Y-%m-01') AND LAST_DAY(NOW())
    ORDER BY event_date ASC
");
$stmt->execute();
$monthly_events = $stmt->fetchAll();
?>

<!DOCTYPE html>
<html lang="uk">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Головна - Система обліку заходів</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body>
    <nav class="navbar navbar-expand-lg navbar-dark bg-dark">
        <div class="container">
            <a class="navbar-brand" href="index.php">Система обліку заходів</a>
            <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarNav">
                <span class="navbar-toggler-icon"></span>
            </button>
            <div class="collapse navbar-collapse" id="navbarNav">
                <ul class="navbar-nav me-auto">
                    <li class="nav-item">
                        <a class="nav-link" href="calendar.php">Календар</a>
                    </li>
                    <?php if (isAdmin()): ?>
                        <li class="nav-item">
                            <a class="nav-link" href="create_event.php">Створити захід</a>
                        </li>
                    <?php endif; ?>
                </ul>
                <ul class="navbar-nav">
                    <?php if (isLoggedIn()): ?>
                        <li class="nav-item">
                            <a class="nav-link" href="profile.php">Профіль (<?php echo $_SESSION['username']; ?>)</a>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link" href="logout.php">Вийти</a>
                        </li>
                    <?php else: ?>
                        <li class="nav-item">
                            <a class="nav-link" href="login.php">Увійти</a>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link" href="register.php">Зареєструватися</a>
                        </li>
                    <?php endif; ?>
                </ul>
            </div>
        </div>
    </nav>

    <div class="container mt-4">
        <div class="row">
            <div class="col-md-8">
                <h2>Найближчі заходи (тиждень)</h2>
                <?php if (empty($upcoming_events)): ?>
                    <p>Немає запланованих заходів на найближчий тиждень.</p>
                <?php else: ?>
                    <div class="list-group">
                        <?php foreach ($upcoming_events as $event): ?>
                            <a href="event.php?id=<?php echo $event['id']; ?>" class="list-group-item list-group-item-action">
                                <div class="d-flex w-100 justify-content-between">
                                    <h5 class="mb-1"><?php echo htmlspecialchars($event['title']); ?></h5>
                                    <small><?php echo date('d.m.Y H:i', strtotime($event['event_date'])); ?></small>
                                </div>
                                <p class="mb-1"><?php echo htmlspecialchars(substr($event['description'], 0, 150)) . '...'; ?></p>
                                <small>
                                    Категорія: <?php echo htmlspecialchars($event['category_name']); ?> |
                                    Учасники: <?php echo $event['current_participants']; ?>
                                    <?php if ($event['max_participants']): ?>
                                        / <?php echo $event['max_participants']; ?>
                                    <?php endif; ?>
                                </small>
                            </a>
                        <?php endforeach; ?>
                    </div>
                <?php endif; ?>

                <h2 class="mt-4">Заходи цього місяця</h2>
                <?php if (empty($monthly_events)): ?>
                    <p>Немає запланованих заходів на цей місяць.</p>
                <?php else: ?>
                    <div class="list-group">
                        <?php foreach ($monthly_events as $event): ?>
                            <a href="event.php?id=<?php echo $event['id']; ?>" class="list-group-item list-group-item-action">
                                <div class="d-flex w-100 justify-content-between">
                                    <h5 class="mb-1"><?php echo htmlspecialchars($event['title']); ?></h5>
                                    <small><?php echo date('d.m.Y H:i', strtotime($event['event_date'])); ?></small>
                                </div>
                                <p class="mb-1"><?php echo htmlspecialchars(substr($event['description'], 0, 150)) . '...'; ?></p>
                                <small>
                                    Категорія: <?php echo htmlspecialchars($event['category_name']); ?> |
                                    Учасники: <?php echo $event['current_participants']; ?>
                                    <?php if ($event['max_participants']): ?>
                                        / <?php echo $event['max_participants']; ?>
                                    <?php endif; ?>
                                </small>
                            </a>
                        <?php endforeach; ?>
                    </div>
                <?php endif; ?>
            </div>

            <div class="col-md-4">
                <div class="card">
                    <div class="card-body">
                        <h5 class="card-title">Швидка навігація</h5>
                        <ul class="list-group">
                            <li class="list-group-item">
                                <a href="calendar.php" class="text-decoration-none">Календар заходів</a>
                            </li>
                            <?php if (isLoggedIn()): ?>
                                <li class="list-group-item">
                                    <a href="my_events.php" class="text-decoration-none">Мої заходи</a>
                                </li>
                            <?php endif; ?>
                            <?php if (isAdmin()): ?>
                                <li class="list-group-item">
                                    <a href="create_event.php" class="text-decoration-none">Створити новий захід</a>
                                </li>
                            <?php endif; ?>
                        </ul>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
