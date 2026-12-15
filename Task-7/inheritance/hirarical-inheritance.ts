class Employee {
    id: number;
    name: string;
    salary: number;

    constructor(id: number, name: string, salary: number) {
        this.id = id;
        this.name = name;
        this.salary = salary;
    }

    displayDetails(): void {
        console.log("Employee ID : ", this.id);
        console.log("Employee Name : ", this.name);
        console.log("Salary : ", this.salary);
    }

    calculateSalary(): number {
        return this.salary;
    }
}

class Developer extends Employee {
    writeCode(): void {
        console.log(`${this.name} is Writing Code...`);
    }

    debugCode(): void {
        console.log(`${this.name} is Debugging Code...`);
    }
}

class Test extends Employee {
    manualTesting(): void {
        console.log(`${this.name} is Performing Manual Testing...`);
    }

    findBugs(): void {
        console.log(`${this.name} is Finding Bugs...`);
    }
}

class SeniorDeveloper extends Developer {
    reviewCode(): void {
        console.log(`${this.name} is Reviewing Code...`);
    }

    designSystem(): void {
        console.log(`${this.name} is Designing System...`);
    }
}

class AutomationTester extends Test {
    writeTestScript(): void {
        console.log(`${this.name} is Writing Test Scripts...`);
    }

    executeScript(): void {
        console.log(`${this.name} is Executing Test Scripts...`);
    }
}

interface SeniorDeveloperTasks {
    reviewCode(): void;
    designSystem(): void;
}

interface AutomationTesterTasks {
    writeTestScript(): void;
    executeScript(): void;
}

class ProjectLead extends Employee implements SeniorDeveloperTasks, AutomationTesterTasks {
    reviewCode(): void {
        console.log(`${this.name} is Reviewing Code...`);
    }

    designSystem(): void {
        console.log(`${this.name} is Designing System...`);
    }

    writeTestScript(): void {
        console.log(`${this.name} is Writing Test Scripts...`);
    }

    executeScript(): void {
        console.log(`${this.name} is Executing Test Scripts...`);
    }

    assignTasks(): void {
        console.log(`${this.name} is Assigning Tasks...`);
    }

    monitorProject(): void {
        console.log(`${this.name} is Monitoring Project...`);
    }

    generateReport(): void {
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