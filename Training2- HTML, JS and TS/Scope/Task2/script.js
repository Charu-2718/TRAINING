// API Configuration
const API_ENDPOINTS = {
    PUBLIC_POSTS: 'https://jsonplaceholder.typicode.com/posts',
    WEATHER_BASE: 'https://api.openweathermap.org/data/2.5/weather'
};

const OPEN_WEATHER_API_KEY = '7997126c77eca92fef2ec189e7ff6e5f';


// DOM Elements
const elements = {
    loadPublicDataBtn: document.getElementById('loadPublicData'),
    loadWeatherDataBtn: document.getElementById('loadWeatherData'),
    publicApiData: document.getElementById('publicApiData'),
    secureApiData: document.getElementById('secureApiData'),
    cityNameInput: document.getElementById('cityName')
};

// Utility Functions
function showLoading(container, message = 'Loading...') {
    container.innerHTML = `<p class="loading">${message}</p>`;
}

function showError(container, error) {
    container.innerHTML = `<div class="error">
        <strong>Error:</strong> ${error.message || error}
    </div>`;
}

function showSuccess(container, message) {
    container.innerHTML = `<div class="success">${message}</div>`;
}

// Generic API fetch function with error handling
async function fetchData(url, options = {}) {
    try {
        console.log('Fetching URL:', url);
        
        const response = await fetch(url, {
            method: 'GET',
            mode: 'cors',
            ...options
        });

        console.log('Response status:', response.status); 
        console.log('Response ok:', response.ok);

        if (!response.ok) {
            const errorText = await response.text();
            console.error('Error response:', errorText); 
            throw new Error(`HTTP error! status: ${response.status} - ${response.statusText}`);
        }

        const data = await response.json();
        console.log('Response data:', data);
        return data;
    } catch (error) {
        console.error('Fetch error details:', error);
        
        if (error.name === 'TypeError' && error.message.includes('fetch')) {
            throw new Error('Network error: Please check your internet connection or try a different browser');
        }
        
        // Handle CORS errors specifically
        if (error.message.includes('CORS') || error.message.includes('cross-origin')) {
            throw new Error('CORS error: Unable to access the API from this domain');
        }
        
        throw error;
    }
}

// Public API Function
async function loadPublicPosts() {
    const container = elements.publicApiData;
    const button = elements.loadPublicDataBtn;

    try {
        button.disabled = true;
        showLoading(container, 'Fetching posts from JSONPlaceholder API...');

        const posts = await fetchData(API_ENDPOINTS.PUBLIC_POSTS);
        const limitedPosts = posts.slice(0, 10);

        if (limitedPosts.length === 0) {
            showError(container, 'No posts found');
            return;
        }

        container.innerHTML = `
            <div class="success">Successfully loaded ${limitedPosts.length} posts</div>
            ${limitedPosts.map(post => `
                <div class="post-item">
                    <div class="post-title">Post #${post.id}: ${post.title}</div>
                    <div class="post-body">${post.body}</div>
                </div>
            `).join('')}
        `;
    } catch (error) {
        console.error('Error loading posts:', error);
        showError(container, error);
    } finally {
        button.disabled = false;
    }
}

// Test API connectivity
async function testAPIConnectivity() {
    try {
        console.log('Testing API connectivity...');
        const testUrl = `${API_ENDPOINTS.WEATHER_BASE}?q=London&appid=${OPEN_WEATHER_API_KEY}&units=metric`;
        console.log('Test URL:', testUrl);
        
        const response = await fetch(testUrl);
        console.log('Test response status:', response.status);
        
        if (response.ok) {
            console.log('API is accessible!');
            return true;
        } else {
            console.error('API test failed:', response.status, response.statusText);
            return false;
        }
    } catch (error) {
        console.error('API connectivity test failed:', error);
        return false;
    }
}

// Secure API Function (Weather)
async function loadWeatherData() {
    const container = elements.secureApiData;
    const button = elements.loadWeatherDataBtn;
    const cityName = elements.cityNameInput.value.trim();

    if (!cityName) {
        showError(container, 'Please enter a city name');
        elements.cityNameInput.focus();
        return;
    }

    try {
        button.disabled = true;
        showLoading(container, `Fetching weather data for ${cityName}...`);

        // Test connectivity first
        console.log('Testing API connectivity before making request...');
        const isConnected = await testAPIConnectivity();
        
        if (!isConnected) {
            throw new Error('Unable to connect to weather API. Please check your internet connection.');
        }

        const url = `${API_ENDPOINTS.WEATHER_BASE}?q=${encodeURIComponent(cityName)}&appid=${OPEN_WEATHER_API_KEY}&units=metric`;
        console.log('Making weather request to:', url);
        
        const weatherData = await fetchData(url);

        displayWeatherData(container, weatherData);

    } catch (error) {
        console.error('Error loading weather data:', error);

        if (error.message.includes('401')) {
            showError(container, 'Invalid API key. Please check your OpenWeatherMap API key.');
        } else if (error.message.includes('404')) {
            showError(container, `City "${cityName}" not found. Please check the spelling and try again.`);
        } else if (error.message.includes('429')) {
            showError(container, 'API rate limit exceeded. Please try again later.');
        } else if (error.message.includes('CORS')) {
            showError(container, 'CORS error: Try opening this page with a local server or use a different browser.');
        } else {
            showError(container, error.message || error);
        }
    } finally {
        button.disabled = false;
    }
}

function displayWeatherData(container, data) {
    const weather = data.weather[0];
    const main = data.main;
    const wind = data.wind;

    container.innerHTML = `
        <div class="success">Weather data loaded successfully for ${data.name}, ${data.sys.country}</div>
        <div class="weather-card">
            <div class="weather-main">${weather.description}</div>
            <div class="weather-temp">${Math.round(main.temp)}°C</div>
            <div class="weather-details">
                <div class="weather-detail">
                    <div class="weather-detail-label">Feels Like</div>
                    <div class="weather-detail-value">${Math.round(main.feels_like)}°C</div>
                </div>
                <div class="weather-detail">
                    <div class="weather-detail-label">Humidity</div>
                    <div class="weather-detail-value">${main.humidity}%</div>
                </div>
                <div class="weather-detail">
                    <div class="weather-detail-label">Pressure</div>
                    <div class="weather-detail-value">${main.pressure} hPa</div>
                </div>
                <div class="weather-detail">
                    <div class="weather-detail-label">Wind Speed</div>
                    <div class="weather-detail-value">${wind.speed} m/s</div>
                </div>
                <div class="weather-detail">
                    <div class="weather-detail-label">Min/Max</div>
                    <div class="weather-detail-value">${Math.round(main.temp_min)}°/${Math.round(main.temp_max)}°C</div>
                </div>
                <div class="weather-detail">
                    <div class="weather-detail-label">Visibility</div>
                    <div class="weather-detail-value">${data.visibility ? (data.visibility / 1000).toFixed(1) + ' km' : 'N/A'}</div>
                </div>
            </div>
        </div>
    `;
}

// Event Listeners
function setupEventListeners() {
    elements.loadPublicDataBtn.addEventListener('click', loadPublicPosts);
    elements.loadWeatherDataBtn.addEventListener('click', loadWeatherData);

    elements.cityNameInput.addEventListener('keypress', function (e) {
        if (e.key === 'Enter') {
            loadWeatherData();
        }
    });

    elements.cityNameInput.addEventListener('input', function () {
        if (elements.secureApiData.querySelector('.error')) {
            elements.secureApiData.innerHTML = '<p class="loading-text">Click the button to load weather data</p>';
        }
    });
}

// Initialize
function init() {
    console.log('API Data Consumer initialized');
    setupEventListeners();
}

if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', init);
} else {
    init();
}

// Export for testing
window.APIConsumer = {
    loadPublicPosts,
    loadWeatherData,
    fetchData
};