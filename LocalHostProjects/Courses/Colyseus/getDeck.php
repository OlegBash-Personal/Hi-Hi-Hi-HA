<?php
require '../System/configConstants.php';
require '../database.php';

$_POST = json_decode(file_get_contents('php://input'), true);

$key = $_POST['key'];
$userID = $_POST['userID'];

if (!isset($userID)) {
    echo 'Data struct error: userID';
    exit;
}
if (!isset($key) || $key != KEY) {
    echo 'Data struct error: key';
    exit;
}
if ($key != KEY) {
    echo 'Data struct error: != KEY';
    exit;
}

$user = R::load('users', $userID);
$selectedCardBeans = $user->WithCondition('cards_users.selected = ?', array(true))->sharedCards;

$selectedIDs = json_encode(array_column($selectedCardBeans, 'id'));

echo $selectedIDs;
