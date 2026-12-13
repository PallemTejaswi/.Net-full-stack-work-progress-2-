"use strict";
class ProjectLead {
    id = 101;
    name = "Arjun";
    salary = 50000;
    displayDetails() {
        console.log(this.id, this.name, this.salary);
    }
    calculateSalary() {
        console.log("Salary : ", this.salary);
    }
    writeCode() {
        console.log("Writing Code...");
    }
    debugCode() {
        console.log("Debugging Code...");
    }
    manualTesting() {
        console.log("Manual Testing...");
    }
    findBugs() {
        console.log("Finding Bugs...");
    }
    reviewCode() {
        console.log("Reviewing Code...");
    }
    designSystem() {
        console.log("Designing System...");
    }
    writeTestScript() {
        console.log("Writing Test Script...");
    }
    executeScript() {
        console.log("Executing Script...");
    }
    assignTasks() {
        console.log("Assigning Tasks...");
    }
    monitorProject() {
        console.log("Monitoring Project...");
    }
    generateReport() {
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
