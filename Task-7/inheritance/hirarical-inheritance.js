"use strict";
class Employee {
    id;
    name;
    salary;
    constructor(id, name, salary) {
        this.id = id;
        this.name = name;
        this.salary = salary;
    }
    displayDetails() {
        console.log("Employee ID : ", this.id);
        console.log("Employee Name : ", this.name);
        console.log("Salary : ", this.salary);
    }
    calculateSalary() {
        return this.salary;
    }
}
class Developer extends Employee {
    writeCode() {
        console.log(`${this.name} is Writing Code...`);
    }
    debugCode() {
        console.log(`${this.name} is Debugging Code...`);
    }
}
class Test extends Employee {
    manualTesting() {
        console.log(`${this.name} is Performing Manual Testing...`);
    }
    findBugs() {
        console.log(`${this.name} is Finding Bugs...`);
    }
}
class SeniorDeveloper extends Developer {
    reviewCode() {
        console.log(`${this.name} is Reviewing Code...`);
    }
    designSystem() {
        console.log(`${this.name} is Designing System...`);
    }
}
class AutomationTester extends Test {
    writeTestScript() {
        console.log(`${this.name} is Writing Test Scripts...`);
    }
    executeScript() {
        console.log(`${this.name} is Executing Test Scripts...`);
    }
}
class ProjectLead extends Employee {
    reviewCode() {
        console.log(`${this.name} is Reviewing Code...`);
    }
    designSystem() {
        console.log(`${this.name} is Designing System...`);
    }
    writeTestScript() {
        console.log(`${this.name} is Writing Test Scripts...`);
    }
    executeScript() {
        console.log(`${this.name} is Executing Test Scripts...`);
    }
    assignTasks() {
        console.log(`${this.name} is Assigning Tasks...`);
    }
    monitorProject() {
        console.log(`${this.name} is Monitoring Project...`);
    }
    generateReport() {
        console.log(`${this.name} is Generating Report...`);
    }
}
let dev = new Developer(101, "Ravi", 40000);
dev.displayDetails();
console.log("Calculated Salary : ", dev.calculateSalary());
dev.writeCode();
dev.debugCode();
console.log("----------------------");
let tester = new Test(102, "Sita", 35000);
tester.displayDetails();
console.log("Calculated Salary : ", tester.calculateSalary());
tester.manualTesting();
tester.findBugs();
console.log("----------------------");
let senior = new SeniorDeveloper(103, "Kiran", 60000);
senior.displayDetails();
senior.writeCode();
senior.debugCode();
senior.reviewCode();
senior.designSystem();
console.log("----------------------");
let autoTester = new AutomationTester(104, "Rani", 45000);
autoTester.displayDetails();
autoTester.manualTesting();
autoTester.findBugs();
autoTester.writeTestScript();
autoTester.executeScript();
console.log("----------------------");
let lead = new ProjectLead(105, "Arjun", 80000);
lead.displayDetails();
console.log("Calculated Salary : ", lead.calculateSalary());
lead.reviewCode();
lead.designSystem();
lead.writeTestScript();
lead.executeScript();
lead.assignTasks();
lead.monitorProject();
lead.generateReport();
