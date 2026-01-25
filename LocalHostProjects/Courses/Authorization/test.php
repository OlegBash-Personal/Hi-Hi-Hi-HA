<?php
//Создание связи. 
/* require '../database.php';

$user = R::load('users', 1);
$card1 = R::load('cards', 1);
$card2 = R::load('cards', 2);

$user -> sharedCardsList[] = $card1;
$user -> sharedCardsList[] = $card2;

R::store($user); */

//Разрыв связи. 
/* require '../database.php';

$user = R::load('users', 1);

unset($user -> sharedCardsList[1]);

R::store($user); */

/* require '../database.php';

$user = R::load('users', 1);

$card1 = R::load('cards', 1);
$card2 = R::load('cards', 2);

$user -> link('cards_users', array('selected' => false)) -> cards = $card1;
$user -> link('cards_users', array('selected' => false)) -> cards = $card2;

R::store($user); */
?>