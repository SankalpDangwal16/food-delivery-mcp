using System.Text.Json;

namespace FoodDeliveryMcp.Server.Mcp;

public class PromptsManager
{
    public object GetPromptsList()
    {
        return new
        {
            prompts = new[]
            {
                new
                {
                    name = "optimize_delivery_route",
                    description = "Challenge: Optimize delivery routes for multiple orders"
                },
                new
                {
                    name = "implement_surge_pricing",
                    description = "Challenge: Implement dynamic surge pricing algorithm"
                },
                new
                {
                    name = "handle_concurrent_orders",
                    description = "Challenge: Design system for concurrent order processing"
                },
                new
                {
                    name = "loyalty_rewards_system",
                    description = "Challenge: Build a comprehensive loyalty rewards program"
                },
                new
                {
                    name = "fraud_detection",
                    description = "Challenge: Develop fraud detection system"
                },
                new
                {
                    name = "realtime_tracking",
                    description = "Challenge: Implement real-time order tracking"
                }
            }
        };
    }

    public object GetPrompt(string promptName)
    {
        return promptName switch
        {
            "optimize_delivery_route" => GetDeliveryRoutePrompt(),
            "implement_surge_pricing" => GetSurgePricingPrompt(),
            "handle_concurrent_orders" => GetConcurrentOrdersPrompt(),
            "loyalty_rewards_system" => GetLoyaltySystemPrompt(),
            "fraud_detection" => GetFraudDetectionPrompt(),
            "realtime_tracking" => GetRealtimeTrackingPrompt(),
            _ => throw new ArgumentException($"Unknown prompt: {promptName}")
        };
    }

    private object GetDeliveryRoutePrompt()
    {
        return new
        {
            name = "optimize_delivery_route",
            description = "Optimize delivery routes for multiple orders",
            arguments = new[]
            {
                new
                {
                    name = "driverId",
                    description = "The driver ID to optimize routes for",
                    required = true
                },
                new
                {
                    name = "maxOrders",
                    description = "Maximum number of orders to batch",
                    required = false
                }
            },
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = new
                    {
                        type = "text",
                        text = @"## Delivery Route Optimization Challenge

You have a delivery driver who needs to deliver multiple orders efficiently. Your task is to:

1. **Analyze the current orders** waiting for delivery
2. **Calculate optimal routes** considering:
   - Distance between locations
   - Order preparation times
   - Delivery time windows
   - Traffic patterns (simulated)
3. **Implement batching logic** to group orders efficiently
4. **Minimize total delivery time** while maintaining food quality

### Requirements:
- Maximum 4 orders per batch
- Consider restaurant pickup locations
- Account for order preparation status
- Optimize for shortest total distance
- Ensure hot food stays hot (30-minute delivery window)

### Evaluation Criteria:
- Algorithm efficiency
- Route optimization quality
- Code clarity and documentation
- Handling of edge cases
- Performance metrics

### Bonus Points:
- Implement real-time route adjustments
- Add traffic simulation
- Consider driver preferences
- Multi-driver coordination"
                    }
                }
            }
        };
    }

    private object GetSurgePricingPrompt()
    {
        return new
        {
            name = "implement_surge_pricing",
            description = "Implement dynamic surge pricing algorithm",
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = new
                    {
                        type = "text",
                        text = @"## Surge Pricing Algorithm Challenge

Design and implement a dynamic pricing system that adjusts delivery fees based on real-time supply and demand.

### Context:
Your food delivery platform needs to balance driver availability with customer demand during peak times.

### Requirements:

1. **Data Analysis**
   - Monitor order volume trends
   - Track driver availability
   - Identify peak demand periods
   - Analyze geographical hotspots

2. **Pricing Algorithm**
   - Base fee calculation
   - Surge multiplier (1.0x to 3.0x)
   - Smooth transitions between price levels
   - Location-based adjustments

3. **Implementation Details**
   - Real-time price updates
   - Customer notification system
   - Driver incentive calculation
   - Price capping mechanisms

4. **Business Rules**
   - Maximum surge: 3x base price
   - Minimum notification time: 5 minutes
   - Gradual price increases (no sudden jumps)
   - Fair distribution of high-value orders

### Evaluation Criteria:
- Algorithm sophistication
- Fairness and transparency
- Performance under load
- Edge case handling
- Code quality and testing

### Data Available:
- Historical order data
- Driver location data
- Restaurant capacity
- Weather conditions (simulated)
- Special events calendar

### Bonus Challenges:
- Machine learning integration
- Predictive pricing
- A/B testing framework
- Customer retention analysis"
                    }
                }
            }
        };
    }

    private object GetConcurrentOrdersPrompt()
    {
        return new
        {
            name = "handle_concurrent_orders",
            description = "Design system for concurrent order processing",
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = new
                    {
                        type = "text",
                        text = @"## Concurrent Order Processing Challenge

Design a robust system to handle thousands of concurrent orders without conflicts or data inconsistencies.

### Scenario:
During peak hours, your platform receives 100+ orders per second. Multiple customers might order from the same restaurant, and limited menu items need proper inventory management.

### Technical Requirements:

1. **Concurrency Control**
   - Thread-safe order creation
   - Atomic inventory updates
   - Prevent double-booking of drivers
   - Handle payment processing conflicts

2. **System Architecture**
   - Queue management system
   - Load balancing strategy
   - Database transaction handling
   - Caching layer design

3. **Error Handling**
   - Graceful degradation
   - Retry mechanisms
   - Deadlock prevention
   - Rollback procedures

4. **Performance Goals**
   - < 100ms order confirmation
   - 99.9% uptime
   - Support 10,000 concurrent users
   - Zero data loss

### Implementation Tasks:
- Design order processing pipeline
- Implement locking mechanisms
- Create monitoring dashboard
- Build stress testing suite
- Document failure scenarios

### Evaluation Criteria:
- Correctness under concurrency
- Performance metrics
- Scalability design
- Error recovery
- Code maintainability

### Advanced Challenges:
- Distributed system design
- Event sourcing implementation
- CQRS pattern application
- Microservices architecture"
                    }
                }
            }
        };
    }

    private object GetLoyaltySystemPrompt()
    {
        return new
        {
            name = "loyalty_rewards_system",
            description = "Build a comprehensive loyalty rewards program",
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = new
                    {
                        type = "text",
                        text = @"## Loyalty Rewards System Challenge

Create a comprehensive loyalty program that increases customer retention and order frequency.

### Program Structure:

1. **Points System**
   - Earn rates: $1 = 10 points
   - Bonus multipliers for categories
   - Special event bonuses
   - Referral rewards

2. **Tier Levels**
   - Bronze: 0-499 points
   - Silver: 500-1999 points
   - Gold: 2000-4999 points
   - Platinum: 5000+ points

3. **Rewards Catalog**
   - Free delivery (100 points)
   - Restaurant discounts (200-500 points)
   - Exclusive menu items (1000 points)
   - Birthday surprises

4. **Gamification Elements**
   - Achievement badges
   - Streak bonuses
   - Challenge missions
   - Leaderboards

### Technical Implementation:
- Points calculation engine
- Tier progression system
- Rewards redemption API
- Analytics dashboard
- Fraud prevention

### Business Rules:
- Points expire after 12 months
- Minimum order for points: $10
- Maximum points per day: 500
- Tier benefits stack

### Required Features:
- Real-time points tracking
- Automated tier upgrades
- Personalized offers
- Points transfer between users
- Integration with payment system

### Evaluation Criteria:
- System completeness
- User experience design
- Scalability considerations
- Data model efficiency
- Testing coverage

### Bonus Features:
- Partner restaurant integration
- Social sharing rewards
- Predictive offer engine
- VIP concierge service"
                    }
                }
            }
        };
    }

    private object GetFraudDetectionPrompt()
    {
        return new
        {
            name = "fraud_detection",
            description = "Develop fraud detection system",
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = new
                    {
                        type = "text",
                        text = @"## Fraud Detection System Challenge

Build an intelligent system to detect and prevent various types of fraud in the food delivery platform.

### Types of Fraud to Detect:

1. **Payment Fraud**
   - Stolen credit cards
   - Chargebacks abuse
   - Promo code exploitation
   - Fake payment confirmations

2. **Account Fraud**
   - Multiple account creation
   - Account takeover attempts
   - Fake customer profiles
   - Bot-driven orders

3. **Delivery Fraud**
   - False delivery claims
   - GPS spoofing by drivers
   - Order tampering
   - Phantom deliveries

4. **Restaurant Fraud**
   - Fake restaurant listings
   - Menu price manipulation
   - False preparation times
   - Quality misrepresentation

### Detection Mechanisms:

1. **Pattern Recognition**
   - Unusual ordering patterns
   - Velocity checks
   - Geographic anomalies
   - Device fingerprinting

2. **Risk Scoring**
   - Real-time risk assessment
   - Weighted factor analysis
   - Historical behavior comparison
   - Network analysis

3. **Machine Learning Models**
   - Anomaly detection
   - Classification algorithms
   - Clustering suspicious activities
   - Predictive modeling

### Implementation Requirements:
- Real-time monitoring system
- Alert management dashboard
- Investigation tools
- Automated response actions
- Reporting and analytics

### Evaluation Criteria:
- Detection accuracy
- False positive rate
- Response time
- System scalability
- Integration capabilities

### Advanced Features:
- Graph-based fraud networks
- Natural language processing for reviews
- Image recognition for food photos
- Behavioral biometrics"
                    }
                }
            }
        };
    }

    private object GetRealtimeTrackingPrompt()
    {
        return new
        {
            name = "realtime_tracking",
            description = "Implement real-time order tracking",
            messages = new[]
            {
                new
                {
                    role = "user",
                    content = new
                    {
                        type = "text",
                        text = @"## Real-Time Order Tracking Challenge

Implement a comprehensive real-time tracking system for orders from placement to delivery.

### System Components:

1. **Location Tracking**
   - Driver GPS updates (every 30 seconds)
   - Geofencing for restaurants
   - Route visualization
   - ETA calculations

2. **Status Updates**
   - Order confirmed
   - Restaurant preparing
   - Driver assigned
   - Picked up
   - On the way
   - Delivered

3. **Communication Layer**
   - WebSocket connections
   - Server-sent events fallback
   - Push notifications
   - SMS updates

4. **Data Architecture**
   - Event streaming
   - State management
   - Cache optimization
   - Database design

### Technical Requirements:

1. **Performance**
   - < 1 second update latency
   - Support 10,000 concurrent trackers
   - Efficient battery usage on mobile
   - Bandwidth optimization

2. **Reliability**
   - Offline capability
   - Automatic reconnection
   - Data consistency
   - Error recovery

3. **Features**
   - Live map visualization
   - Driver phone/chat integration
   - Photo proof of delivery
   - Customer feedback loop

### Implementation Tasks:
- Design WebSocket protocol
- Build location service
- Create notification system
- Implement map integration
- Develop mobile SDKs

### Evaluation Criteria:
- Real-time performance
- System reliability
- User experience
- Scalability design
- Code architecture

### Bonus Challenges:
- AR delivery visualization
- Multi-stop route tracking
- Traffic integration
- Weather impact analysis"
                    }
                }
            }
        };
    }
}