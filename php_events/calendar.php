<?php
require_once 'includes/functions.php';

// Отримання поточного місяця/року або з параметрів
$month = isset($_GET['month']) ? intval($_GET['month']) : intval(date('m'));
$year = isset($_GET['year']) ? intval($_GET['year']) : intval(date('Y'));

// Отримання всіх заходів на вибраний місяць
$start_date = date('Y-m-d', strtotime("$year-$month-01"));
$end_date = date('Y-m-t', strtotime($start_date));

$stmt = $pdo->prepare("
    SELECT events.*, categories.name as category_name, 
           (SELECT COUNT(*) FROM event_participants WHERE event_id = events.id) as current_participants 
    FROM events 
    LEFT JOIN categories ON events.category_id = categories.id 
    WHERE event_date BETWEEN ? AND ? 
    ORDER BY event_date ASC
");
$stmt->execute([$start_date . ' 00:00:00', $end_date . ' 23:59:59']);
$events = $stmt->fetchAll();

// Групування заходів по датах
$eventsByDate = [];
foreach ($events as $event) {
    $date = date('Y-m-d', strtotime($event['event_date']));
    if (!isset($eventsByDate[$date])) {
        $eventsByDate[$date] = [];
    }
    $eventsByDate[$date][] = $event;
}
?>

<!DOCTYPE html>
<html lang="uk">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Календар заходів</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet">
    <style>
        .calendar-day {
            min-height: 100px;
            border: 1px solid #ddd;
        }
        .event-item {
            margin: 2px;
            padding: 2px 5px;
            background-color: #f8f9fa;
            border-radius: 3px;
            font-size: 0.8em;
        }
    </style>
</head>
<body>
    <div class="container mt-5">
        <h2 class="text-center mb-4">Календар заходів - <?php echo date('F Y', strtotime("$year-$month-01")); ?></h2>
        
        <div class="d-flex justify-content-between mb-4">
            <a href="?month=<?php echo $month-1; ?>&year=<?php echo $year; ?>" class="btn btn-primary">&lt; Попередній місяць</a>
            <a href="index.php" class="btn btn-secondary">На головну</a>
            <a href="?month=<?php echo $month+1; ?>&year=<?php echo $year; ?>" class="btn btn-primary">Наступний місяць &gt;</a>
        </div>

        <div class="row">
            <div class="col">
                <div class="calendar">
                    <?php
                    $firstDay = date('w', strtotime("$year-$month-01"));
                    $daysInMonth = date('t', strtotime("$year-$month-01"));
                    $weeks = ceil(($firstDay + $daysInMonth) / 7);
                    
                    // Назви днів тижня
                    $dayNames = ['Нд', 'Пн', 'Вт', 'Ср', 'Чт', 'Пт', 'Сб'];
                    echo '<div class="row">';
                    foreach ($dayNames as $dayName) {
                        echo '<div class="col text-center"><strong>' . $dayName . '</strong></div>';
                    }
                    echo '</div>';
                    
                    // Календарна сітка
                    $dayCount = 1;
                    for ($week = 0; $week < $weeks; $week++) {
                        echo '<div class="row">';
                        for ($day = 0; $day < 7; $day++) {
                            echo '<div class="col calendar-day p-1">';
                            if (($week == 0 && $day >= $firstDay) || ($week > 0 && $dayCount <= $daysInMonth)) {
                                echo '<div class="text-end">' . $dayCount . '</div>';
                                
                                // Показ заходів для цього дня
                                $currentDate = date('Y-m-d', strtotime("$year-$month-$dayCount"));
                                if (isset($eventsByDate[$currentDate])) {
                                    foreach ($eventsByDate[$currentDate] as $event) {
                                        echo '<div class="event-item">';
                                        echo '<a href="event.php?id=' . $event['id'] . '">';
                                        echo htmlspecialchars($event['title']);
                                        echo '</a>';
                                        echo '</div>';
                                    }
                                }
                                
                                $dayCount++;
                            }
                            echo '</div>';
                        }
                        echo '</div>';
                    }
                    ?>
                </div>
            </div>
        </div>
    </div>
</body>
</html>
