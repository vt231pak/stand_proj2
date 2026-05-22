<?php
require_once 'includes/functions.php';

if (!isAdmin()) {
    header('Location: index.php');
    exit();
}

$error = '';
$success = '';

if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $title = $_POST['title'] ?? '';
    $description = $_POST['description'] ?? '';
    $category_id = $_POST['category_id'] ?? '';
    $location = $_POST['location'] ?? '';
    $event_date = $_POST['event_date'] ?? '';
    $age_restriction = $_POST['age_restriction'] ?? null;
    $max_participants = $_POST['max_participants'] ?? null;
    
    if (empty($title) || empty($description) || empty($category_id) || empty($location) || empty($event_date)) {
        $error = 'Всі обов\'язкові поля повинні бути заповнені';
    } else {
        try {
            $stmt = $pdo->prepare("INSERT INTO events (title, description, category_id, location, event_date, age_restriction, max_participants, created_by) VALUES (?, ?, ?, ?, ?, ?, ?, ?)");
            $stmt->execute([$title, $description, $category_id, $location, $event_date, $age_restriction, $max_participants, $_SESSION['user_id']]);
            
            $success = 'Захід успішно створено';
        } catch(PDOException $e) {
            $error = 'Помилка при створенні заходу. Спробуйте пізніше.';
        }
    }
}

// Отримання списку категорій
$categories = $pdo->query("SELECT * FROM categories")->fetchAll();
?>

<!DOCTYPE html>
<html lang="uk">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Створення заходу</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet">
</head>
<body>
    <div class="container mt-5">
        <div class="row justify-content-center">
            <div class="col-md-8">
                <h2 class="text-center mb-4">Створення нового заходу</h2>
                
                <?php if ($error): ?>
                    <div class="alert alert-danger"><?php echo $error; ?></div>
                <?php endif; ?>
                
                <?php if ($success): ?>
                    <div class="alert alert-success"><?php echo $success; ?></div>
                <?php endif; ?>

                <form method="POST">
                    <div class="mb-3">
                        <label for="title" class="form-label">Назва заходу*</label>
                        <input type="text" class="form-control" id="title" name="title" required>
                    </div>
                    
                    <div class="mb-3">
                        <label for="description" class="form-label">Опис*</label>
                        <textarea class="form-control" id="description" name="description" rows="4" required></textarea>
                    </div>
                    
                    <div class="mb-3">
                        <label for="category_id" class="form-label">Категорія*</label>
                        <select class="form-control" id="category_id" name="category_id" required>
                            <option value="">Виберіть категорію</option>
                            <?php foreach ($categories as $category): ?>
                                <option value="<?php echo $category['id']; ?>"><?php echo htmlspecialchars($category['name']); ?></option>
                            <?php endforeach; ?>
                        </select>
                    </div>
                    
                    <div class="mb-3">
                        <label for="location" class="form-label">Місце проведення*</label>
                        <input type="text" class="form-control" id="location" name="location" required>
                    </div>
                    
                    <div class="mb-3">
                        <label for="event_date" class="form-label">Дата та час проведення*</label>
                        <input type="datetime-local" class="form-control" id="event_date" name="event_date" required>
                    </div>
                    
                    <div class="mb-3">
                        <label for="age_restriction" class="form-label">Вікове обмеження</label>
                        <input type="number" class="form-control" id="age_restriction" name="age_restriction" min="0">
                    </div>
                    
                    <div class="mb-3">
                        <label for="max_participants" class="form-label">Максимальна кількість учасників</label>
                        <input type="number" class="form-control" id="max_participants" name="max_participants" min="1">
                    </div>
                    
                    <button type="submit" class="btn btn-primary">Створити захід</button>
                    <a href="index.php" class="btn btn-secondary">Назад</a>
                </form>
            </div>
        </div>
    </div>
</body>
</html>
