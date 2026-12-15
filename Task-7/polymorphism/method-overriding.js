"use strict";
// ==========================================
// 1. SINGLE INHERITANCE
// ==========================================
class Animal {
    name;
    constructor(name) {
        this.name = name;
    }
    eat() {
        console.log(this.name + " is eating");
    }
}
class Dog extends Animal {
    bark() {
        console.log(this.name + " is barking");
    }
}
console.log("----- Single Inheritance -----");
let dog = new Dog("Tommy");
dog.eat();
dog.bark();
// ==========================================
// 2. MULTILEVEL INHERITANCE
// ==========================================
class Grandparent {
    grandfatherName;
    constructor(grandfatherName) {
        this.grandfatherName = grandfatherName;
    }
    showGrandparent() {
        console.log("Grandparent Name: " + this.grandfatherName);
    }
}
class Parent extends Grandparent {
    fatherName;
    constructor(grandfatherName, fatherName) {
        super(grandfatherName);
        this.fatherName = fatherName;
    }
    showParent() {
        console.log("Parent Name: " + this.fatherName);
    }
}
class Child extends Parent {
    childName;
    constructor(grandfatherName, fatherName, childName) {
        super(grandfatherName, fatherName);
        this.childName = childName;
    }
    showChild() {
        console.log("Child Name: " + this.childName);
    }
}
console.log("\n----- Multilevel Inheritance -----");
let child = new Child("Ramesh", "Suresh", "Kiran");
child.showGrandparent();
child.showParent();
child.showChild();
// ==========================================
// 3. HIERARCHICAL INHERITANCE
// ==========================================
class Vehicle {
    brand;
    constructor(brand) {
        this.brand = brand;
    }
    start() {
        console.log(this.brand + " vehicle is starting");
    }
}
class Car extends Vehicle {
    drive() {
        console.log(this.brand + " car is driving");
    }
}
class Bike extends Vehicle {
    ride() {
        console.log(this.brand + " bike is riding");
    }
}
console.log("\n----- Hierarchical Inheritance -----");
let car = new Car("Toyota");
car.start();
car.drive();
let bike = new Bike("Honda");
bike.start();
bike.ride();
class Son {
    fatherProperty() {
        console.log("Son inherits qualities from Father");
    }
    motherProperty() {
        console.log("Son inherits qualities from Mother");
    }
    childProperty() {
        console.log("Son has his own qualities");
    }
}
console.log("\n----- Multiple Inheritance -----");
let son = new Son();
son.fatherProperty();
son.motherProperty();
son.childProperty();
class Person {
    name;
    constructor(name) {
        this.name = name;
    }
    displayPerson() {
        console.log("Person Name: " + this.name);
    }
}
class Student extends Person {
    rollNo;
    constructor(name, rollNo) {
        super(name);
        this.rollNo = rollNo;
    }
    displayStudent() {
        console.log("Roll Number: " + this.rollNo);
    }
    playSports() {
        console.log(this.name + " is playing sports");
    }
}
class Teacher extends Person {
    subject;
    constructor(name, subject) {
        super(name);
        this.subject = subject;
    }
    displayTeacher() {
        console.log("Subject: " + this.subject);
    }
}
console.log("\n----- Hybrid Inheritance -----");
let student = new Student("Tejaswi", 101);
student.displayPerson();
student.displayStudent();
student.playSports();
let teacher = new Teacher("Suresh", "Computer Science");
teacher.displayPerson();
teacher.displayTeacher();
// ==========================================
// 6. POLYMORPHISM - METHOD OVERRIDING
// ==========================================
class Bank {
    interestRate() {
        console.log("General Bank Interest Rate: 5%");
    }
}
class SBI extends Bank {
    interestRate() {
        console.log("SBI Interest Rate: 7%");
    }
}
class HDFC extends Bank {
    interestRate() {
        console.log("HDFC Interest Rate: 8%");
    }
}
console.log("\n----- Runtime Polymorphism -----");
let bank;
bank = new SBI();
bank.interestRate();
bank = new HDFC();
bank.interestRate();
