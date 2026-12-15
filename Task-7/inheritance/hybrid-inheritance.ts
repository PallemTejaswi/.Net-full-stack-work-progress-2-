interface Employee {
    id: number;
    name: string;
    salary: number;
    displayDetails(): void;
    calculateSalary(): void;
}

interface Developer extends Employee {
    writeCode(): void;
    debugCode(): void;
}

interface Test extends Employee {
    manualTesting(): void;
    findBugs(): void;
}

interface SeniorDeveloper extends Developer {
    reviewCode(): void;
    designSystem(): void;
}

interface AutomationTester extends Test {
    writeTestScript(): void;
    executeScript(): void;
}

class ProjectLead implements SeniorDeveloper, AutomationTester {
    id = 101;
    name = "Tejaswi";
    salary = 500000;

    displayDetails(): void {
        console.log(this.id, this.name, this.salary);
    }

    calculateSalary(): void {
        console.log("Salary : ", this.salary);
    }

    writeCode(): void {
        console.log("Writing Code...");
    }

    debugCode(): void {
        console.log("Debugging Code...");
    }

    manualTesting(): void {
        console.log("Manual Testing...");
    }

    findBugs(): void {
        console.log("Finding Bugs...");
    }

    reviewCode(): void {
        console.log("Reviewing Code...");
    }

    designSystem(): void {
        console.log("Designing System...");
    }

    writeTestScript(): void {
        console.log("Writing Test Script...");
    }

    executeScript(): void {
        console.log("Executing Script...");
    }

    assignTasks(): void {
        console.log("Assigning Tasks...");
    }

    monitorProject(): void {
        console.log("Monitoring Project...");
    }

    generateReport(): void {
        console.log("Generating Report...");
    }
}

let lead = new ProjectLead();

lead.displayDetails();
lead.calculateSalary();
lead.writeCode();
lead.debugCode();
lead.manualTesting();
lead.findBugs();
lead.reviewCode();
lead.designSystem();
lead.writeTestScript();
lead.executeScript();
lead.assignTasks();
lead.monitorProject();
lead.generateReport();