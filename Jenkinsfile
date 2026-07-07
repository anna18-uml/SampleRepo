pipeline {
    agent any

    options {
        timestamps()
    }

    stages {
        stage('Checkout') {
            steps {
                checkout scm
            }
        }

        stage('Setup .NET') {
            steps {
                script {
                    if (isUnix()) {
                        sh 'dotnet --info'
                    } else {
                        bat 'dotnet --info'
                    }
                }
            }
        }

        stage('Restore') {
            steps {
                script {
                    if (isUnix()) {
                        sh 'dotnet restore SampleRepo.sln'
                    } else {
                        bat 'dotnet restore SampleRepo.sln'
                    }
                }
            }
        }

        stage('Build') {
            steps {
                script {
                    if (isUnix()) {
                        sh 'dotnet build SampleRepo.sln --no-restore --configuration Release'
                    } else {
                        bat 'dotnet build SampleRepo.sln --no-restore --configuration Release'
                    }
                }
            }
        }

        stage('Test') {
            steps {
                script {
                    if (isUnix()) {
                        sh 'dotnet test SampleRepo.sln --no-build --configuration Release --verbosity normal'
                    } else {
                        bat 'dotnet test SampleRepo.sln --no-build --configuration Release --verbosity normal'
                    }
                }
            }
        }
    }

    post {
        always {
            script {
                echo "Build Status: ${currentBuild.currentResult}"
                echo "Branch: ${env.BRANCH_NAME ?: 'N/A'}"
            }
        }
    }
}
