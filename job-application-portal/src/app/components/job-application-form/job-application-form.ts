
import { Component, OnInit } from '@angular/core';
import {
  ReactiveFormsModule,
  FormBuilder,
  FormGroup,
  FormArray,
  Validators,
  AbstractControl,
  ValidationErrors,
  ValidatorFn
} from '@angular/forms';

import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

import { ApplicationService } from '../../services/application.service';

import { nameValidator } from '../../validators/name.validator';
import { emailDomainValidator } from '../../validators/email-domain.validator';
import { passwordStrengthValidator } from '../../validators/password-strength.validator';
import { passwordMatchValidator } from '../../validators/password-match.validator';
import { minimumAgeValidator } from '../../validators/minimum-age.validator';
import { usernameValidator } from '../../validators/username.validator';

@Component({
  selector: 'app-job-application-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './job-application-form.html',
  styleUrl: './job-application-form.css'
})
export class JobApplicationForm implements OnInit {

  applicationForm!: FormGroup;

  submitted = false;
  successMessage = '';

  qualifications = [
    'B.Tech',
    'B.E',
    'B.Sc',
    'BCA',
    'MCA',
    'M.Tech',
    'MBA'
  ];

  jobRoles = [
    'Frontend Developer',
    'Backend Developer',
    'Full Stack Developer',
    'Software Tester',
    'Data Analyst',
    'UI/UX Designer'
  ];

  experienceTypes = ['Fresher', 'Experienced'];

  proficiencyLevels = [
    'Beginner',
    'Intermediate',
    'Advanced'
  ];

  constructor(
    private fb: FormBuilder,
    private applicationService: ApplicationService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.createForm();
    this.handleExperienceChanges();
  }

  // Create main application form
  createForm(): void {

    this.applicationForm = this.fb.group({

      personalInformation: this.fb.group({

        fullName: [
          '',
          [
            Validators.required,
            Validators.minLength(3),
            nameValidator()
          ]
        ],

        email: [
          '',
          [
            Validators.required,
            Validators.email,
            emailDomainValidator()
          ]
        ],

        phoneNumber: [
          '',
          [
            Validators.required,
            Validators.minLength(10),
            Validators.maxLength(10),
            Validators.pattern(/^[0-9]{10}$/)
          ]
        ],

        dateOfBirth: [
          '',
          [
            Validators.required,
            minimumAgeValidator(18)
          ]
        ],

        gender: ['', Validators.required],

        address: [
          '',
          [
            Validators.required,
            Validators.minLength(10)
          ]
        ],

        city: ['', Validators.required],

        pinCode: [
          '',
          [
            Validators.required,
            Validators.pattern(/^[0-9]{6}$/)
          ]
        ]

      }),

      educationalInformation: this.fb.group({

        qualification: ['', Validators.required],

        specialization: ['', Validators.required],

        collegeName: ['', Validators.required],

        graduationYear: [
          '',
          [
            Validators.required,
            Validators.min(1950),
            Validators.max(new Date().getFullYear())
          ]
        ],

        percentage: [
          '',
          [
            Validators.required,
            Validators.min(0),
            Validators.max(100)
          ]
        ]

      }),

      professionalInformation: this.fb.group({

        jobRole: ['', Validators.required],

        experienceType: ['Fresher', Validators.required],

        yearsOfExperience: [''],

        previousCompany: [''],

        expectedSalary: [
          '',
          [
            Validators.required,
            Validators.min(15000)
          ]
        ],

        preferredLocation: ['', Validators.required],

        noticePeriod: ['']

      }),

      skills: this.fb.array([
        this.createSkill()
      ]),

      projects: this.fb.array([]),

      accountInformation: this.fb.group({

        username: [
          '',
          [
            Validators.required,
            Validators.minLength(5),
            usernameValidator()
          ]
        ],

        password: [
          '',
          [
            Validators.required,
            passwordStrengthValidator()
          ]
        ],

        confirmPassword: [
          '',
          Validators.required
        ],

        terms: [
          false,
          Validators.requiredTrue
        ]

      }, {
        validators: passwordMatchValidator()
      })

    });

  }

  // Get form groups
  get personalInformation(): FormGroup {
    return this.applicationForm.get('personalInformation') as FormGroup;
  }

  get educationalInformation(): FormGroup {
    return this.applicationForm.get('educationalInformation') as FormGroup;
  }

  get professionalInformation(): FormGroup {
    return this.applicationForm.get('professionalInformation') as FormGroup;
  }

  get accountInformation(): FormGroup {
    return this.applicationForm.get('accountInformation') as FormGroup;
  }

  // Get skills FormArray
  get skills(): FormArray {
    return this.applicationForm.get('skills') as FormArray;
  }

  // Get projects FormArray
  get projects(): FormArray {
    return this.applicationForm.get('projects') as FormArray;
  }

  // Create skill group
  createSkill(): FormGroup {

    return this.fb.group({

      skillName: ['', Validators.required],

      proficiencyLevel: ['', Validators.required]

    }, {
      validators: this.duplicateSkillValidator()
    });

  }

  // Prevent duplicate skill names
  duplicateSkillValidator(): ValidatorFn {

    return (control: AbstractControl): ValidationErrors | null => {

      const skillName = control.get('skillName')?.value?.trim().toLowerCase();

      if (!skillName) {
        return null;
      }

      const duplicate = this.skills?.controls.some(
        skill =>
          skill !== control &&
          skill.get('skillName')?.value?.trim().toLowerCase() === skillName
      );

      return duplicate ? { duplicateSkill: true } : null;

    };

  }

  // Create project group
  createProject(): FormGroup {

    return this.fb.group({

      projectTitle: ['', Validators.required],

      technologiesUsed: ['', Validators.required],

      projectDescription: [
        '',
        [
          Validators.required,
          Validators.minLength(20)
        ]
      ],

      githubUrl: [
        '',
        Validators.pattern(/^https?:\/\/.+$/)
      ]

    });

  }

  // Add skill
  addSkill(): void {

    if (this.skills.length < 10) {
      this.skills.push(this.createSkill());
    }

  }

  // Remove skill
  removeSkill(index: number): void {

    if (this.skills.length > 1) {
      this.skills.removeAt(index);
      this.validateDuplicateSkills();
    }

  }

  // Recheck duplicate skills
  validateDuplicateSkills(): void {

    this.skills.controls.forEach(skill => {
      skill.updateValueAndValidity();
    });

  }

  // Add project
  addProject(): void {
    this.projects.push(this.createProject());
  }

  // Remove project
  removeProject(index: number): void {
    this.projects.removeAt(index);
  }

  // Conditional validation based on experience
  handleExperienceChanges(): void {

    const experienceControl =
      this.professionalInformation.get('experienceType');

    experienceControl?.valueChanges.subscribe(value => {

      const yearsControl =
        this.professionalInformation.get('yearsOfExperience');

      const companyControl =
        this.professionalInformation.get('previousCompany');

      const noticeControl =
        this.professionalInformation.get('noticePeriod');

      if (value === 'Experienced') {

        yearsControl?.setValidators([
          Validators.required,
          Validators.min(1)
        ]);

        companyControl?.setValidators([
          Validators.required
        ]);

        noticeControl?.setValidators([
          Validators.required
        ]);

      } else {

        yearsControl?.clearValidators();
        companyControl?.clearValidators();
        noticeControl?.clearValidators();

        yearsControl?.reset('');
        companyControl?.reset('');
        noticeControl?.reset('');

      }

      yearsControl?.updateValueAndValidity();
      companyControl?.updateValueAndValidity();
      noticeControl?.updateValueAndValidity();

    });

  }

  // Submit application
  submitApplication(): void {

    this.submitted = true;
    this.successMessage = '';

    if (this.applicationForm.invalid) {

      this.applicationForm.markAllAsTouched();
      return;

    }

    const formData = this.applicationForm.getRawValue();

    // Exclude account information and passwords
    const application = {

      personalInformation: formData.personalInformation,

      educationalInformation: formData.educationalInformation,

      professionalInformation: formData.professionalInformation,

      skills: formData.skills,

      projects: formData.projects

    };

    this.applicationService.addApplication(application);

    this.successMessage = 'Your job application has been submitted successfully!';

    this.applicationForm.reset();

    this.skills.clear();
    this.skills.push(this.createSkill());

    this.projects.clear();

    this.submitted = false;

    this.applicationForm.get('professionalInformation.experienceType')
      ?.setValue('Fresher');

  }

  // Reset form
  resetForm(): void {

    this.applicationForm.reset();

    this.skills.clear();
    this.skills.push(this.createSkill());

    this.projects.clear();

    this.applicationForm.get('professionalInformation.experienceType')
      ?.setValue('Fresher');

    this.submitted = false;
    this.successMessage = '';

  }

  // Populate complete sample application using setValue
  fillSampleData(): void {

    this.applicationForm.setValue({

      personalInformation: {
        fullName: 'Pallem Tejaswi',
        email: 'tejaswi@gmail.com',
        phoneNumber: '9876543210',
        dateOfBirth: '2003-01-15',
        gender: 'Female',
        address: 'Gudlavalleru Andhra Pradesh',
        city: 'Gudlavalleru',
        pinCode: '521356'
      },

      educationalInformation: {
        qualification: 'B.Tech',
        specialization: 'Information Technology',
        collegeName: 'Engineering College',
        graduationYear: 2027,
        percentage: 85
      },

      professionalInformation: {
        jobRole: 'Frontend Developer',
        experienceType: 'Fresher',
        yearsOfExperience: '',
        previousCompany: '',
        expectedSalary: 25000,
        preferredLocation: 'Vijayawada',
        noticePeriod: ''
      },

      skills: [
        {
          skillName: 'Angular',
          proficiencyLevel: 'Intermediate'
        }
      ],

      projects: [],

      accountInformation: {
        username: 'tejaswi01',
        password: 'Job@123',
        confirmPassword: 'Job@123',
        terms: true
      }

    });

  }

  // Update selected details using patchValue
  updatePersonalInformation(): void {

    this.personalInformation.patchValue({
      city: 'Vijayawada',
      address: 'Vijayawada Andhra Pradesh'
    });

  }

  // Retrieve all form values
  getFormValues(): void {

    console.log(this.applicationForm.getRawValue());

  }

  // Check field errors
  hasError(group: FormGroup, field: string): boolean {

    const control = group.get(field);

    return !!(
      control &&
      control.invalid &&
      (control.touched || control.dirty)
    );

  }

}
