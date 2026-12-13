<a id="readme-top"></a>

<!-- PROJECT LOGO -->
<br />
<div align="center">
  <a href="https://github.com/Kunikazu723/CodeReviews.Console.Flashcards">
    <img src="images/logo.jpg" alt="Logo" width="600">
  </a>

<h3 align="center">Flashcards-TUI</h3>

  <p align="center">
    Simple Flashcards management application with a neath Text-based User Interface (TUI).
    <br />
  </p>
</div>

<!-- TABLE OF CONTENTS -->
<details>
  <summary>Table of Contents</summary>
  <ol>
    <li>
      <a href="#about-the-project">About The Project</a>
      <ul>
        <li><a href="#built-with">Built With</a></li>
      </ul>
    </li>
    <li>
      <a href="#getting-started">Getting Started</a>
      <ul>
        <li><a href="#prerequisites">Prerequisites</a></li>
        <li><a href="#installation">Installation</a></li>
      </ul>
    </li>
    <li><a href="#usage">Usage</a></li>
  </ol>
</details>



<!-- ABOUT THE PROJECT -->
## About The Project

![Main Menu Screen Shot][product-screenshot]

Flashcards TUI is a simple flashcards application with a Text-Based User Interface (TUI). With it you can create stacks of flashcards, create flashcards, study your flashcards and track your study scores while also producing small reposrst with useful informations.
<details>
  <summary>Features</summary>
  <ol>
    <li>Stack management</li>
    <li>Flashcards management</li>
    <li>
      Study Area
      <ul>
        <li>Study your stacks of flashcards and get a score</li>
        <li>View previous study sessions</li>
        <li>Generate small yearly summaries (Average score and study sessions per month per stack)</li>
      </ul>
    </li>
  </ol>
</details>

<p align="right">(<a href="#readme-top">back to top</a>)</p>



### Built With
* ![Dotnet](https://img.shields.io/badge/dotnet_10-purple?style=for-the-badge&logo=.NET)
* ![SQL-Server](https://img.shields.io/badge/MS_SQL-blue?style=for-the-badge)

<p align="right">(<a href="#readme-top">back to top</a>)</p>



<!-- GETTING STARTED -->
## Getting Started

### Prerequisites

* [Microsoft SQL Server](https://www.microsoft.com/en/sql-server/sql-server-downloads) 
* [.NET 10+](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
* [SQL Server Management Studio](https://learn.microsoft.com/en-us/ssms/install/install) or any other SQL Server client that support local databases.

### Installation

> [!CAUTION]
> Remember to rename appsettings.example.json to appsettings.json, otherwise the app will crash

1. Clone the repo
   ```sh
   git clone https://github.com/Kunikazu723/CodeReviews.Console.Flashcards.git
   ```
2. Edit appsettings.example.json with your local database connection string and if the database should be seeded with initial data.
   ```json
   {
    "ConnectionStrings": {
      "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=[Database Name][Trusted_Connection=True;TrustServerCertificate=True]"
    },
    "SeedDatabase": true
    }
   ```
   By defult it uses MSSQLLocalDb instance, feel free to change it into anohter instance

3. Restore external dependencies
   ```sh
   dotnet restore
   ```
4. Run the app
   ```sh
   dotnet run
   ```
<p align="right">(<a href="#readme-top">back to top</a>)</p>

## Usage

The main menu will display the available features. Each feature is has a sub-menu dedicated to its functionalities such as creating stacks, creating flashcards, removing flashcards, removing stacks, etc.

Navigation should be intuitive, with each dedicated area sepparated, highliting the study area which has a neat report generation feature.

<p align="right">(<a href="#readme-top">back to top</a>)</p>

## Architectural Choices

Most choices revolve around the User Interface since the database and data access is pretty standard. 

### User Interface

User Interface was built using [Spectre.Console Library][Spectre-url]. Tables, colors, prompts and all were built using this package, without it the project would take way longer to be finished or it would be very ugly. 

Instead of a procedural line by line user interface, I opted to make thing a little bit more dynamic by simulating screen changes (From menu to sub-menus instead of just writing below the sub-menu, the console is cleared and the sub-menu is displayed). This produces less cognitive overload from screen polution by displaying only what the user chooses to manage in a previous menu.

### Data Access Layer

All data is accessed through Data Access Objects before being passed down to the User Interface. By making use of DAOs, fixing an error or updating how data should be handled is easier since all of its access is clearly defined in specialized objects.

Access of joined data is done with [Data Transfer Objects](https://en.wikipedia.org/wiki/Data_transfer_object).


### Database

All Flashcards must be linked to a Stack, the same goes to Study Sessions. This produces a one-to-many relationship with Stacks to Flashcards and Stacks to Study Sessions. Again, when data presentatino requires more information than one single table provides, DTOs are used to pass this information to the UI layer.

<p align="right">(<a href="#readme-top">back to top</a>)</p>

## Reflection on the development experience

Honestly, this was a very difficult project. At first I thought this wasn't going to take as long as it did take. The struggle started with installing SQL Server, then choosing which edition, then handling all the minor differences from SQLite, but that was the fun bit. What was not fun for me was spending a long time building the User Interface but I guess that's on me for being such a perfectionist. I could've just made a simple crude terminal UI but I chose to make a dynamic interface with selection prompts, tables and stuff. 

What took me by surprise was the sheer amount of things I don't yet know/understand. From handling generic types to pivoting a table in SQL Server (I still don't quite fully understand the syntax and inner workings but I managed to do it by banging my head against the wall for a time). Also, for the minor differences, data types of SQL Server overwhelmed me at the start of development, but later I not only learned them but appreciated their free, out of the box, functionalites (datetime2 and their related functions are a blessing).

What I struggled hard and still struggle is knowing what is the proper way of setting up the database (Why localdb? Should I learn docker to set up sql server containers? Should I read from sql files? If so where and how should I store them in the app? Should I use MSSQLLocalDB instance that came with my installation of sql server?). I have many questions, many doubts that arose from building this seemingly simple flashcards application, but I guess they will be answered with time, patience and persistence.

<!-- MARKDOWN LINKS & IMAGES -->
<!-- https://www.markdownguide.org/basic-syntax/#reference-style-links -->
[contributors-shield]: https://img.shields.io/github/contributors/Kunikazu723/CodeReviews.Console.Flashcards.svg?style=for-the-badge
[contributors-url]: https://github.com/Kunikazu723/CodeReviews.Console.Flashcards/graphs/contributors
[forks-shield]: https://img.shields.io/github/forks/Kunikazu723/CodeReviews.Console.Flashcards.svg?style=for-the-badge
[forks-url]: https://github.com/Kunikazu723/CodeReviews.Console.Flashcards/network/members
[stars-shield]: https://img.shields.io/github/stars/Kunikazu723/CodeReviews.Console.Flashcards.svg?style=for-the-badge
[stars-url]: https://github.com/Kunikazu723/CodeReviews.Console.Flashcards/stargazers
[issues-shield]: https://img.shields.io/github/issues/Kunikazu723/CodeReviews.Console.Flashcards.svg?style=for-the-badge
[issues-url]: https://github.com/Kunikazu723/CodeReviews.Console.Flashcards/issues
[license-shield]: https://img.shields.io/github/license/Kunikazu723/CodeReviews.Console.Flashcards.svg?style=for-the-badge
[license-url]: https://github.com/Kunikazu723/CodeReviews.Console.Flashcards/blob/master/LICENSE.txt
[linkedin-shield]: https://img.shields.io/badge/-LinkedIn-black.svg?style=for-the-badge&logo=linkedin&colorB=555
[linkedin-url]: https://linkedin.com/in/linkedin_username
[product-screenshot]: images/main-menu-screenshot.jpg
<!-- Shields.io badges. You can a comprehensive list with many more badges at: https://github.com/inttter/md-badges -->
[Next.js]: https://img.shields.io/badge/next.js-000000?style=for-the-badge&logo=nextdotjs&logoColor=white
[Next-url]: https://nextjs.org/
[React.js]: https://img.shields.io/badge/React-20232A?style=for-the-badge&logo=react&logoColor=61DAFB
[React-url]: https://reactjs.org/
[Vue.js]: https://img.shields.io/badge/Vue.js-35495E?style=for-the-badge&logo=vuedotjs&logoColor=4FC08D
[Vue-url]: https://vuejs.org/
[Angular.io]: https://img.shields.io/badge/Angular-DD0031?style=for-the-badge&logo=angular&logoColor=white
[Angular-url]: https://angular.io/
[Svelte.dev]: https://img.shields.io/badge/Svelte-4A4A55?style=for-the-badge&logo=svelte&logoColor=FF3E00
[Svelte-url]: https://svelte.dev/
[Laravel.com]: https://img.shields.io/badge/Laravel-FF2D20?style=for-the-badge&logo=laravel&logoColor=white
[Laravel-url]: https://laravel.com
[Bootstrap.com]: https://img.shields.io/badge/Bootstrap-563D7C?style=for-the-badge&logo=bootstrap&logoColor=white
[Bootstrap-url]: https://getbootstrap.com
[JQuery.com]: https://img.shields.io/badge/jQuery-0769AD?style=for-the-badge&logo=jquery&logoColor=white
[JQuery-url]: https://jquery.com 
[Spectre-url]: https://spectreconsole.net/