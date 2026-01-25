<?php
require '../database.php';

$cardsNames = array('Archer', 'SnowGolem', 'Warrior', 'HellArcher', 'HellGolem', 'HellWarrior', 'BlueWarrior', 'GreenWarrior', 'ShadowWarrior');

foreach ($cardsNames as $name) {
    $card = R::dispense('cards');
    $card->name = $name;
    R::store($card);
}
