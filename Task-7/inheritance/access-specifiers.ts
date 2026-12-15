class College {
    private name?: string;
    private location?: string;
    private static c2?: College;
    private static count: number = 0;

    private constructor(name: string, location: string) {
        this.name = name;
        this.location = location;
    }

    public static createObject(name: string, loc: string) {
        if (this.count <= 1) {
            this.c2 = new College(name, loc);
            this.count++;

            console.log("Object created successfully");
            console.log("College Name:", this.c2.name);
            console.log("College Location:", this.c2.location);
        } else {
            console.log("Failed to create Object. Limit reached");
        }
    }
}

College.createObject("RVIT", "Guntur");
College.createObject("GEC", "Gudlavalleru");
College.createObject("ABC", "Vijayawada");