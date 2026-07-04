# TODO
Create a appsettings.Example.json with all the defualt localhost values and jwt keys, ofc cant have the Seq API keys. Then tell them to rename it so everything runs but hese are the configs for deauflt setup.

Dockercompose runs seq and database. Can we make seq only accept from api from defualt?

Need to use dotnet ef to update the databse, the first time before running the backend

Then should be able to run everything and good

The Proxy and API both use Serilog to log to the terminal and Seq serer

# Seq
This is the logging server i use to hold all the logs in 1 place.

Seq runs in the docker compose where u can also find/change login creds. By defualt seq will accept any indjest resquests but for this project services must authenticate with seq and to do this u need to log into seq page and create api keys for each server. Would also recemend adding a extra attribute for which server this log is from in the api key. Add the api keys to there respective appsettings.

# Proxy

## Middlewares
### CheckContentTypeMiddleware
This middleware check if a request has content-type header it must contain 'application/json' as this api only accepts json.

## Transform added to YARP
This adds headers to the Poxy request from the route metadata's allow list. There are other headers that YARP creates and will add to the request like the content-length. This also will create a log with the valid and original request headers.

# API

## Database
Just to store the Identity tables for authenticatino. This is runnin in the docker compose all you need to do is add the connection string in the appsettings. SHOW FORMAT/DEFUALT STRING

## Identiy 
makes it simple easy as its build in
Very simple and lax password options for easer teting

## JWT tokens
This is for somone to authenticate with the backend not just the api. Will need to add a key in appsettings.

## AuthenticationController
We have 1 controller with three end points "register", "login" and "checkauth". "Register" and "login" both take in json data that then gets pass through a DTO for some validation before using the imput. "Checkauth" just checks that u have a valid JWT token in you headers.

# SETUP

## Proxy CONFIG

## API CONFIG
