// Imports
using System.Text.Json.Serialization;
using System.Text.Json;
using System.Net;
using System.Text.RegularExpressions;
using System.Diagnostics;

// Class to make the Api Request
class ApiRequest
{
    private static readonly HttpClient client = new HttpClient();

    // Get the data using the external API by request.
    public static async Task<string?> GetDataAsync(string url)
    {
        try
        {
            // Use the already formated url.
            HttpResponseMessage response = await client.GetAsync(url);
            Console.WriteLine(response);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine("\nException Caught!");
            Console.WriteLine("Message :{0} ", e.Message);
            return null;
        }
    }
}

// Class to treat the multiple questions JSON response from the API
public class TriviaResponse
{
    [JsonPropertyName("response_code")]
    public int ResponseCode { get; set; }
    
    [JsonPropertyName("results")]
    public List<TriviaQuestion> Results { get; set; }
}

// Class to decode HTML entities present in the questions
public static class StringExtensions
{
    public static string DecodeHtmlEntities(this string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;
        
        // First pass: Use WebUtility.HtmlDecode for standard HTML entities
        string decoded = WebUtility.HtmlDecode(text);
        
        // Second pass: Handle any remaining numeric entities
        decoded = Regex.Replace(decoded, @"&#(\d+);", match => 
        {
            int code = int.Parse(match.Groups[1].Value);
            return char.ConvertFromUtf32(code);
        });
        
        return decoded;
    }
}

// Class to treat each question in the response and decode the HTML entities present
public class TriviaQuestion
{
    [JsonPropertyName("type")]
    public string Type { get; set; }
    
    [JsonPropertyName("difficulty")]
    public string Difficulty { get; set; }
    
    private string _category;
    [JsonPropertyName("category")]
    public string Category 
    { 
        get => _category?.DecodeHtmlEntities();
        set => _category = value; 
    }
    
    private string _question;
    [JsonPropertyName("question")]
    public string Question 
    { 
        get => _question?.DecodeHtmlEntities();
        set => _question = value; 
    }
    
    private string _correctAnswer;
    [JsonPropertyName("correct_answer")]
    public string CorrectAnswer 
    { 
        get => _correctAnswer?.DecodeHtmlEntities();
        set => _correctAnswer = value; 
    }
    
    private List<string> _incorrectAnswers;
    [JsonPropertyName("incorrect_answers")]
    public List<string> IncorrectAnswers 
    { 
        get => _incorrectAnswers?.Select(a => a.DecodeHtmlEntities()).ToList();
        set => _incorrectAnswers = value; 
    }
    
    // Helper property to get all answers shuffled
    public List<string> AllAnswers
    {
        get
        {
            var answers = new List<string>(IncorrectAnswers) { CorrectAnswer };
            return answers.OrderBy(x => Guid.NewGuid()).ToList();
        }
    }
}

// App class
class App
{
    public static async Task Main(String[] args)
    {
        // Define a flag for the user interactions loops.
        bool flag = false;
        
        // Variables.
        String url;
        int category, amount, choice, input;

        // Possible categories in the open trivia database.
       Dictionary<int, String> categories = new Dictionary<int, String>{
                                                                            {8, "Any Category"}, {9, "General Knowledge"}, {10, "Books"}, {11, "Film"}, {12, "Music"},
                                                                            {13, "Musicals&Theater"}, {14, "Television"}, {15, "Video Games"}, {16, "Board Games"},
                                                                            {17, "Science & Nature"}, {18, "Computers"}, {19, "Mathematics"}, {20, "Mythology"}, {21, "Sports"},
                                                                            {22, "Geography"}, {23, "History"}, {24, "Politics"}, {25, "Art"}, {26, "Celebrities"},
                                                                            {27, "Animals"}, {28, "Vehicles"}, {29, "Comics"}, {30, "Gadgets"}, {31, "Anime&Manga"},
                                                                            {32, "Cartoon&Animations"}
                                                                        };
        // Clear console for better starting display.
        Console.Clear();

        // Main interaction loop
        while (true)
        {   
            // Intro Header
            Console.WriteLine("=========================Trivia-App=========================");
            // Asks the user for the category and the amount of questions, preferably 5+
            Console.WriteLine("\nOptions:");
            Console.WriteLine("1. Show all categories");
            Console.WriteLine("2. Play");
            Console.WriteLine("3. Exit app");

            do
            {   
                // Get the input for the user, allow repetition in case of invalid input.
                Console.Write("Enter your choice: ");
                flag = int.TryParse(Console.ReadLine(), out choice);
                if (!flag)
                {
                    Console.WriteLine("Invalid input. Please enter a number corresponding to the options.");
                }
            }while (!flag);

            // Continue the app with the option chosen by the user
            switch (choice)
            {
                case 1:
                    for(int i=8, col=0; i<=32; i++, col++)
                    {
                        // Break a line after 6 entries
                        if(col%6 == 0) Console.Write("\n");
                        
                        // Print the category and its code
                        Console.Write($"|{i} - {categories[i]}| ");
                    }
                    Console.WriteLine();
                    break;
                case 2:
                    // Ask the user for the category and the amount of questions, preferably 5+
                    Console.WriteLine("Choose the category 9-32 or use 8 for Any");
                    do
                    {   
                        // Get the input for the user, allow repetition in case of invalid input.
                        Console.Write("Enter your choice: ");
                        flag = int.TryParse(Console.ReadLine(), out choice);
                        if (!flag || choice<8 || choice>32)
                        {
                            Console.WriteLine("Invalid input. Please enter a number corresponding to a category.");
                        }
                    }while (!flag);

                    // Check it the category Any has been chosen
                    if(choice == 8) category = 0;
                    else category = choice;

                    // Get the amount of questions from the user
                    Console.WriteLine("Choose the amount of questions 5 < x < 20, some categories only have a limited amount of questions");
                    do
                    {   
                        // Get the input for the user, allow repetition in case of invalid input.
                        Console.Write("Enter your choice: ");
                        flag = int.TryParse(Console.ReadLine(), out choice);
                        if (!flag || choice<0 || choice>20)
                        {
                            Console.WriteLine("Invalid input. Please enter a number > 0 and < 20.");
                        }
                    }while (!flag);
                    amount = choice;

                    // Format the URL for the API request using the user inputs
                    url = $"https://opentdb.com/api.php?amount={amount}&category={category}";

                    // Make the API request and retrieve the json response
                    string response = await ApiRequest.GetDataAsync(url);

                    if (response != null)
                    {
                        // Parse the JSON response into our model
                        var triviaResponse = JsonSerializer.Deserialize<TriviaResponse>(response);
                        
                        if (triviaResponse?.Results != null && triviaResponse.Results.Count > 0)
                        {
                            // Loop through each question in the results
                            foreach (var question in triviaResponse.Results)
                            {
                                Console.Clear(); // Clear console for each question
                                Console.WriteLine($"Category: {question.Category}");
                                Console.WriteLine($"Difficulty: {question.Difficulty}");
                                Console.WriteLine($"Question: {question.Question}");
                                Console.WriteLine();
                                
                                // Get all answers and shuffle them
                                var allAnswers = question.AllAnswers;
                                
                                // Display the choices
                                for (int p = 0; p < allAnswers.Count; p++)
                                {
                                    Console.WriteLine($"{p + 1}. {allAnswers[p]}"); // Start from 1 for better UX
                                }
                                
                                Console.WriteLine();
                                Console.WriteLine("Your Answer (enter the number): ");
                                
                                // Expect the answer from the user, retry in case of invalid input
                                do
                                {
                                    flag = int.TryParse(Console.ReadLine(), out input);
                                    if (!flag || input < 1 || input > allAnswers.Count)
                                    {
                                        Console.WriteLine($"Invalid input. Please enter a number between 1 and {allAnswers.Count}.");
                                    }
                                } while (!flag || input < 1 || input > allAnswers.Count);
                                
                                // Check if the answer is correct, change input back to 0 indexation.
                                if (allAnswers[input - 1] == question.CorrectAnswer)
                                {
                                    Console.WriteLine("Congratulations! Your answer is correct!!!!");
                                }
                                else
                                {
                                    Console.WriteLine($"Sorry, that's incorrect!");
                                    Console.WriteLine($"The correct answer is: {question.CorrectAnswer}.");
                                }
                                
                                Console.WriteLine("\nPress any key to continue to the next question...");
                                Console.ReadKey();
                                Console.WriteLine();
                            }
                            // Show the user the Buffer is now empty and return back to the app start
                            Console.WriteLine("You've completed all questions!");
                            Console.WriteLine("\nPress any key to return to the Menu...");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        }
                        else
                        {
                            Console.WriteLine("No questions were returned from the API.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Failed to retrieve data from the API.");
                    }
                    break;
                case 3:
                    //Just end the application
                    return;
                default:
                    // Allow user to retry in case of invalid input.
                    Console.WriteLine("Invalid option, please try again.");
                    break;
            }           
        }
    }
}