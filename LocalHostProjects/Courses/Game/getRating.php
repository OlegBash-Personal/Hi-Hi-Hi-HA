<?php
require '../database.php';

$userID = $_POST['userID'];

if (!isset($userID)) {
    echo 'Data struct error';
    exit;
}

$user = R::load('users', $userID);
$rating = $user->fetchAs('ratings')->rating;

echo 'OK|' . $rating->win . '|' . $rating->loss;
