"""Simple OOP example to mirror the .NET experiments."""

from dataclasses import dataclass


@dataclass
class Animal:
    name: str

    def speak(self) -> None:
        raise NotImplementedError


class Dog(Animal):
    def speak(self) -> None:
        print(f"{self.name} says woof!")


def demonstrate_oop() -> None:
    dog = Dog(name="Rover")
    dog.speak()
