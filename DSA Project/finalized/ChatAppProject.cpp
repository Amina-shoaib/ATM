#include <iostream>
#include <fstream>
#include <limits>

using namespace std;

// ANSI escape codes for text and background colors
#define ANSI_COLOR_RESET "\033[0m"
#define ANSI_COLOR_RED "\033[91m"
#define ANSI_COLOR_GREEN "\033[92m"
#define ANSI_COLOR_BLUE "\033[94m"
#define ANSI_COLOR_ORANGE "\033[33m"
#define ANSI_COLOR_PURPLE "\033[45m"
#define ANSI_COLOR_LIGHT_YELLOW "\033[93;1m"

// Constants for array sizes
const int MAX_USERS = 100;

// User structure to store user information
struct User {
    string username;
    User* next; // Next user in the linked list of users
    User* connection; // Next user in the graph (connected user)
};

// Message structure to store message information
struct Message {
    string sender;
    string receiver;
    string content;
    Message* next; // Next message in the linked list of messages
};

// Function to clear the screen
void clearScreen() {
#ifdef _WIN32
    system("cls");
#else
    system("clear");
#endif
}

// ChatApp class to manage the messaging app
class ChatApp {
private:
    User* users[MAX_USERS]; // Array of pointers to users (head of user linked list)
    User* graph[MAX_USERS]; // Array representing the user graph
    Message* messageQueue; // Head of the message queue
    int userCount = 0;

public:
    ChatApp() {
        messageQueue = nullptr;
        for (int i = 0; i < MAX_USERS; ++i) {
            users[i] = nullptr;
            graph[i] = nullptr;
        }
        loadUsersFromFile("users.txt"); // Load users from file during initialization
        loadConnectionsFromFile("connections.txt"); // Load connections from file during initialization
    }

    ~ChatApp() {
        saveUsersToFile("users.txt"); // Save users to file before exiting
        saveChatHistoriesToFile("chat_histories.txt"); // Save chat histories to file before exiting
        saveConnectionsToFile("connections.txt"); // Save connections to file before exiting
    }

    // Requirement: Linked list for user management
    void addUser(const string& username) {
        clearScreen();

        // Check if the username already exists
        if (findUser(username) != nullptr) {
            cout << ANSI_COLOR_RED << "Error: User " << username << " already exists!" << ANSI_COLOR_RESET << "\n";
            return;
        }

        if (userCount < MAX_USERS) {
            User* newUser = new User{ username, nullptr, nullptr };
            users[userCount] = newUser;
            graph[userCount] = newUser;
            userCount++;
            cout << ANSI_COLOR_GREEN << "User " << username << " added successfully!" << ANSI_COLOR_RESET << "\n";
        } else {
            cout << ANSI_COLOR_RED << "Error: Maximum user limit reached!" << ANSI_COLOR_RESET << "\n";
        }
    }

    // Requirement: Graph representation for user connections
    void addConnection(const string& username1, const string& username2) {
        clearScreen();
        User* user1 = findUser(username1);
        User* user2 = findUser(username2);

        if (user1 != nullptr && user2 != nullptr) {
            // Add connection in the graph (linked list)
            user1->connection = user2;
            user2->connection = user1;

            cout << ANSI_COLOR_GREEN << "Connection added between " << username1 << " and " << username2 << "." << ANSI_COLOR_RESET << "\n";
        } else {
            cout << ANSI_COLOR_RED << "Error: One or both users not found!" << ANSI_COLOR_RESET << "\n";
        }
    }

    // Requirement: Queue for message handling
void sendMessage(const string& sender, const string& receiver, const string& content) {
    clearScreen();
    User* senderUser = findUser(sender);
    User* receiverUser = findUser(receiver);

    if (senderUser != nullptr && receiverUser != nullptr) {
        // Check if there is a connection between sender and receiver
        if (senderUser->connection == receiverUser && receiverUser->connection == senderUser) {
            // Add message to the queue
            Message* newMessage = new Message{ sender, receiver, content, nullptr };
            if (messageQueue == nullptr) {
                messageQueue = newMessage;
            } else {
                Message* current = messageQueue;
                while (current->next != nullptr) {
                    current = current->next;
                }
                current->next = newMessage;
            }

            cout << ANSI_COLOR_GREEN << "Message sent successfully!" << ANSI_COLOR_RESET << "\n";
        } else {
            cout << ANSI_COLOR_RED << "Error: Users not connected! Please establish a connection first." << ANSI_COLOR_RESET << "\n";
        }
    } else {
        cout << ANSI_COLOR_RED << "Error: One or both users not found!" << ANSI_COLOR_RESET << "\n";
    }
}


    // Requirement: Linked list for chat histories
    void displayChatHistory(const string& username) {
        clearScreen();
        User* user = findUser(username);

        if (user != nullptr) {
            cout << "Chat History for " << username << ":\n";
            Message* current = messageQueue;
            while (current != nullptr) {
                if (current->sender == username || current->receiver == username) {
                    cout << current->content << "\n";
                }
                current = current->next;
            }
        } else {
            cout << ANSI_COLOR_RED << "No chat history available for " << username << "." << ANSI_COLOR_RESET << "\n";
        }
    }

    // Show user connections
    void showConnections(const string& username) {
        clearScreen();
        User* user = findUser(username);

        if (user != nullptr) {
            cout << "Connections for " << username << ":\n";
            if (user->connection != nullptr) {
                cout << user->connection->username << "\n";
            } else {
                cout << ANSI_COLOR_RED << "No connections available for " << username << "." << ANSI_COLOR_RESET << "\n";
            }
        } else {
            cout << ANSI_COLOR_RED << "User not found!" << ANSI_COLOR_RESET << "\n";
        }
    }

    // Load user data from file
    void loadUsersFromFile(const string& filename) {
        ifstream file(filename);
        if (file.is_open()) {
            string username;
            while (file >> username) {
                addUser(username);
            }
            file.close();
            cout << ANSI_COLOR_BLUE << "Users loaded from file successfully!" << ANSI_COLOR_RESET << "\n";
        } else {
            cout << ANSI_COLOR_RED << "Unable to open file: " << filename << ANSI_COLOR_RESET << "\n";
        }
    }

    // Save user data to file
    void saveUsersToFile(const string& filename) {
        ofstream file(filename);
        if (file.is_open()) {
            for (int i = 0; i < userCount; ++i) {
                file << users[i]->username << "\n";
            }
            file.close();
            cout << ANSI_COLOR_BLUE << "Users saved to file successfully!" << ANSI_COLOR_RESET << "\n";
        } else {
            cout << ANSI_COLOR_RED << "Unable to open file: " << filename << ANSI_COLOR_RESET << "\n";
        }
    }

    // Save chat histories to file
    void saveChatHistoriesToFile(const string& filename) {
        ofstream file(filename);
        if (file.is_open()) {
            Message* current = messageQueue;
            while (current != nullptr) {
                file << current->sender << " " << current->receiver << " " << current->content << "\n";
                current = current->next;
            }
            file.close();
            cout << ANSI_COLOR_BLUE << "Chat histories saved to file successfully!" << ANSI_COLOR_RESET << "\n";
        } else {
            cout << ANSI_COLOR_RED << "Unable to open file: " << filename << ANSI_COLOR_RESET << "\n";
        }
    }

    // Save user connections to file
    void saveConnectionsToFile(const string& filename) {
        ofstream file(filename);
        if (file.is_open()) {
            for (int i = 0; i < userCount; ++i) {
                if (users[i]->connection != nullptr) {
                    file << users[i]->username << " " << users[i]->connection->username << "\n";
                }
            }
            file.close();
            cout << ANSI_COLOR_BLUE << "Connections saved to file successfully!" << ANSI_COLOR_RESET << "\n";
        } else {
            cout << ANSI_COLOR_RED << "Unable to open file: " << filename << ANSI_COLOR_RESET << "\n";
        }
    }

    // Load user connections from file
    void loadConnectionsFromFile(const string& filename) {
        ifstream file(filename);
        if (file.is_open()) {
            string username1, username2;
            while (file >> username1 >> username2) {
                addConnection(username1, username2);
            }
            file.close();
            cout << ANSI_COLOR_BLUE << "Connections loaded from file successfully!" << ANSI_COLOR_RESET << "\n";
        } else {
            cout << ANSI_COLOR_RED << "Unable to open file: " << filename << ANSI_COLOR_RESET << "\n";
        }
    }

private:
    User* findUser(const string& username) {
        for (int i = 0; i < userCount; ++i) {
            if (users[i] != nullptr && users[i]->username == username) {
                return users[i];
            }
        }
        return nullptr;
    }
};

int main() {
    ChatApp chatApp;

    int choice;
    string username, receiver, content;

    do {
        cout << ANSI_COLOR_PURPLE << ANSI_COLOR_LIGHT_YELLOW << "\n\t\t\t\t==== Messaging App Menu ====\n" << ANSI_COLOR_RESET;
        cout << ANSI_COLOR_ORANGE << "\n\t\t\t 1. Add User\n" << ANSI_COLOR_RESET;
        cout << ANSI_COLOR_ORANGE << "\n\t\t\t 2. Add Connection\n" << ANSI_COLOR_RESET;
        cout << ANSI_COLOR_ORANGE << "\n\t\t\t 3. Send Message\n" << ANSI_COLOR_RESET;
        cout << ANSI_COLOR_ORANGE << "\n\t\t\t 4. Display Chat History\n" << ANSI_COLOR_RESET;
        cout << ANSI_COLOR_ORANGE << "\n\t\t\t 5. Show Connections\n" << ANSI_COLOR_RESET;
        cout << ANSI_COLOR_ORANGE << "\n\t\t\t 6. Save Users, Chat Histories, and Connections to File\n" << ANSI_COLOR_RESET;
        cout << ANSI_COLOR_ORANGE << "\n\t\t\t 7. Exit\n" << ANSI_COLOR_RESET;
        cout << ANSI_COLOR_ORANGE << "\n\t\t\t    Enter your choice: ";
        
        while (!(cin >> choice) || choice < 1 || choice > 7) {
            cout << ANSI_COLOR_RED << "Invalid choice. Please enter a number between 1 and 7." << ANSI_COLOR_RESET << "\n";
            cin.clear();  // Clear input buffer to restore cin to a usable state
            cin.ignore(std::numeric_limits<std::streamsize>::max(), '\n');  // Ignore the last input
        }

        switch (choice) {
            case 1:
                cout << ANSI_COLOR_ORANGE << "\n\t\t\t   Enter username: " << ANSI_COLOR_RESET;
                cin >> username;
                chatApp.addUser(username);
                break;
            case 2:
                cout << ANSI_COLOR_ORANGE << "\n\t\t\t   Enter username 1: " << ANSI_COLOR_RESET;
                cin >> username;
                cout << ANSI_COLOR_ORANGE << "\n\t\t\t   Enter username 2: " << ANSI_COLOR_RESET;
                cin >> receiver;
                chatApp.addConnection(username, receiver);
                break;
            case 3:
                cout << ANSI_COLOR_ORANGE << "\n\t\t\t   Enter sender's username: " << ANSI_COLOR_RESET;
                cin >> username;
                cout << ANSI_COLOR_ORANGE << "\n\t\t\t   Enter receiver's username: " << ANSI_COLOR_RESET;
                cin >> receiver;
                cout << ANSI_COLOR_ORANGE << "\n\t\t\t   Enter message: " << ANSI_COLOR_RESET;
                cin.ignore(); // Clear the input buffer
                getline(cin, content);
                chatApp.sendMessage(username, receiver, content);
                break;
            case 4:
                cout << ANSI_COLOR_ORANGE << "\n\t\t\t   Enter username to display chat history: " << ANSI_COLOR_RESET;
                cin >> username;
                chatApp.displayChatHistory(username);
                break;
            case 5:
                cout << ANSI_COLOR_ORANGE << "\n\t\t\t   Enter username to show connections: " << ANSI_COLOR_RESET;
                cin >> username;
                chatApp.showConnections(username);
                break;
            case 6:
                chatApp.saveUsersToFile("users.txt");
                chatApp.saveChatHistoriesToFile("chat_histories.txt");
                chatApp.saveConnectionsToFile("connections.txt");
                break;
            case 7:
                cout << ANSI_COLOR_PURPLE << "Exiting the application. Goodbye!" << ANSI_COLOR_RESET << "\n";
                break;
            default:
                cout << ANSI_COLOR_RED << "Invalid choice. Please try again." << ANSI_COLOR_RESET << "\n";
        }

        // Wait for the user to press enter before clearing the screen
        cout << ANSI_COLOR_ORANGE << "Press Enter to continue..." << ANSI_COLOR_RESET;
        cin.ignore();
        cin.get();

        // Clear the screen
        clearScreen();

    } while (choice != 7);

    return 0;
}