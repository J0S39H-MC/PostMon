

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
                 def settings = readYaml file: 'PostMon.WorkerService/appsettings.yaml'
                 settings.PostMon.S3Bucket = S3_AWS_BUCKET
                 //writeFile file: 'PostMon.WorkerService/appsettings.yaml', data: settings, overwrite: true
                 String ymlFile = writeYaml file: 'PostMon.WorkerService/appsettings.yaml', returnText: true, data: settings, overwrite: true
                 echo ymlFile
                 echo S3_AWS_BUCKET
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
                      
                      //bat 'sudo systemctl stop PostMon.WorkerService'
                      bat 'whoami'
                      bat 'scp  -o stricthostkeychecking=no  -i ' + KEY_FILE_PATH + ' "artifacts\\PostMon.WorkerService" '  +  env.SYSTEM_USER +'@'+ env.DEVELOPMENT+':'+POST_TRADE_MONITOR_APP_PATH           
                      // start service 
                      //bat 'sudo systemctl start PostMon.WorkerService'
                      //bat 'pidof PostMon.WorkerService'
              }
        }
    }
}