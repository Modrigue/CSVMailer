# CSV Mailer

Windows application to prepare emails to a list of recipients from a CSV file. Can be used to send emails to schools, universities, etc... from a mail template.

## Features

- Load a CSV file containing a list of recipients with their name, email, and other information.
- Select recipients to send emails to.
- Prepare emails topic, content and attachments to a list of recipients and open the default mail client of the computer to send the emails.

## Settings

The settings are modifiable and are stored localized in the .exe.config file.

- Subject
- Body
- Attachments

## CSV file specification

The CSV file must have the following columns, in that order:
- name
- City
- Type
- Website
- Phone
- Email
- Address
