
pipeline {
    // docker agent 
    agent any
    triggers {
        githubPush()
    }
    stages {
        stage('Restore Packages'){
           steps{
               bat 'dotnet restore PostMon.sln'
            }
         }
        stage('Clean'){
           steps{
               bat 'dotnet clean PostMon.sln --configuration Release'
            }
         }
        stage('Build'){
           steps{             
               bat 'dotnet build PostMon.sln --configuration Release --no-restore'
            }
         }
         stage('Unit Test'){
            steps {
                 bat 'dotnet test PostMon.Test/PostMon.Test.csproj --configuration Release --no-restore'
              }
           }
        stage('Configure'){
          steps{            
             script {     
                 echo 'configuring'
                 bat 'cd ./PostMon.WorkerService/'                 
                 def settings = readYaml file: 'PostMon.WorkerService/postmonservice.yaml'
                 settings.PostMon.S3Bucket = S3_AWS_BUCKET 
                 settings.PostMon.InboundFilePath = POSTMON_INB_FILEPATH
                 settings.PostMon.OutboundFilePath = POSTMON_OTB_FILEPATH
                 writeYaml file: 'PostMon.WorkerService/postmonservice.yaml', data: settings, overwrite: true

                 def appsettings = readJSON file: 'PostMon.WorkerService/appsettings.json', returnPojo: true

                 appsettings.AWS.ProfilesLocation = AWS_PROFILE_LOCATION
                 appsettings.each { key, value ->
                    
                    if (key == 'AWS'){
                    
                       value[2] = AWS_PROFILE_LOCATION
                    }

                    echo "key = $key , value = $value"
                }
                 //echo 'appsettings values' + appsettings
                 //appsetings['AWS']['ProfilesLocation'] = AWS_PROFILE_LOCATION
                 //writeJSON file: 'PostMon.WorkerService/appsettings.json', json: appsettings 
             }            
          }
        }
        stage('Publish'){
              steps{               
                bat 'cd PostMon.WorkerService'
                bat 'dotnet publish PostMon.WorkerService -c Release -r linux-x64 --self-contained=true -p:PublishSingleFile=true -p:GenerateRuntimeConfigurationFiles=true -p:UseAppHost=true  -o artifacts' 
              }
        }
         stage('Deploy'){
             // if branch is master update version number.
                 steps{
                      bat 'whoami'                      
                      bat 'scp  -o stricthostkeychecking=no  -i ' + KEY_FILE_PATH + ' "artifacts\\*" '  +  env.SYSTEM_USER +'@'+ env.DEVELOPMENT+':'+POSTMON_APP_PATH                                         
             }
        }
    }
}