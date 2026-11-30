
# Conference and Seminar Registration System
## Project Overview
A conference sessions,speakers and attendee registration management system.The system is 
expected to add sessions,register attendees to sessions,block registrartion when
a session is full,list attendees per seesion.
## Problem Statement
Managing conference and seminar registration manually using spreadsheet or paper forms often lead to overbooked sessions, scheduling conflicts, and long queue at the registration desks. Organizers lack real-time visibilty into room capacities, while registration staff struggle to quickly verify attendee lists or issue credentials on the event day. There is a need for a centralized Visual Basic desktop application tat automates sessions capacity tracking, enforce booking limits, separates organizers and front-desk permissions, and streamlines on-site attendee check-ins.

## USER ROLES:
Organizer: Full access to create, edit, and delete sessions, set room capacities, and view master attendance reports.
Registartion Desk / Attendee: Restricted view focused on browsing avalilable sessions, registering participants, and checking people in.

## Visual Explanation
sequenceDiagram
    actor Attendee
    participant Form as Registration Form
    participant Logic as Registration Logic
    participant DB as Database

    Attendee->>Form: Enter attendee details
    Attendee->>Form: Select session
    Form->>Logic: Submit registration
    Logic->>DB: Check existing registration
    DB-->>Logic: Registration status

    alt Already registered
        Logic-->>Form: Duplicate registration error
        Form-->>Attendee: Display error
    else Not registered
        Logic->>DB: Retrieve session capacity
        DB-->>Logic: Capacity information
        Logic->>DB: Count registered attendees
        DB-->>Logic: Current registration count

        alt Session is full
            Logic-->>Form: Registration rejected
            Form-->>Attendee: Session is full
        else Seats available
            Logic->>DB: Save attendee registration
            DB-->>Logic: Registration saved
            Logic-->>Form: Registration successful
            Form-->>Attendee: Display confirmation
        end
    end

## TECHNOLOGIES USED:
    1. Visual Basic
    2. MySQL Workbench & Server
    3. Version Control- Git & Github
