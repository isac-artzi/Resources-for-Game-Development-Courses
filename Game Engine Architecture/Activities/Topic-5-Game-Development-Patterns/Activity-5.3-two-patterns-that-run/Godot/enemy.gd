# enemy.gd
# Put this on the root node (Node2D) of your enemy scene: enemy.tscn
# OBSERVER PATTERN, the part that sends the news. It does not know who listens.
class_name Enemy
extends Node2D

signal died(enemy: Enemy)        # other nodes can connect to this

var health := 10
var points := 1

func take_damage(amount: int) -> void:
	health -= amount
	if health > 0:
		return
	died.emit(self)              # tell everybody who listens
	queue_free()
