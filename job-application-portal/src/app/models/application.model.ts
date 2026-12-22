
export interface PersonalInformation {
  fullName: string;
  email: string;
  phoneNumber: string;
  dateOfBirth: string;
  gender: string;
  address: string;
  city: string;
  pinCode: string;
}

export interface EducationalInformation {
  qualification: string;
  specialization: string;
  collegeName: string;
  graduationYear: number;
  percentage: number;
}

export interface ProfessionalInformation {
  jobRole: string;
  experienceType: string;
  yearsOfExperience?: number;
  previousCompany?: string;
  expectedSalary: number;
  preferredLocation: string;
  noticePeriod?: string;
}

export interface Skill {
  skillName: string;
  proficiencyLevel: string;
}

export interface Project {
  projectTitle: string;
  technologiesUsed: string;
  projectDescription: string;
  githubUrl: string;
}

export interface Application {
  id: number;
  personalInformation: PersonalInformation;
  educationalInformation: EducationalInformation;
  professionalInformation: ProfessionalInformation;
  skills: Skill[];
  projects: Project[];
}
