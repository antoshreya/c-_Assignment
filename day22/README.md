# Set 5 – GenAI Prompt Engineering for Retail Support

## Business Scenario

A retail support team uses Generative AI (GenAI) to draft customer responses and product descriptions. The team needs consistent, accurate, and high-quality outputs.

Prompt engineering helps the team provide clear instructions, define the expected output format, specify the audience and tone, and prevent misleading information.

---

# Task 1: Rewrite "Describe this Product"

## Objective

Rewrite a vague prompt into a structured prompt that generates a 50-word product description with a specified audience, tone, and prohibited claims.

### Before Prompt

```text
Describe this product.
```

### Problems with the Before Prompt

- Does not specify the target audience.
- Does not mention the required word count.
- Does not define the writing tone.
- Does not restrict unsupported product claims.
- Does not specify the expected output.

### After Prompt

```text
You are a professional retail product description writer.

Write a product description of exactly 50 words
for the following product.

Product: Wireless Bluetooth Headphones

Target Audience:
Students and working professionals.

Tone:
Friendly, engaging, and professional.

Requirements:
1. Explain the product's main features.
2. Highlight its usefulness for the target audience.
3. Use simple and attractive language.
4. Keep the description exactly 50 words.

Prohibited Claims:
1. Do not claim medical benefits.
2. Do not claim guaranteed performance.
3. Do not invent battery life or technical specifications.
4. Do not make unsupported quality or durability claims.

Output:
Provide only the product description.
```

### Example Output

Wireless Bluetooth Headphones offer convenient wireless listening for students and working professionals. Their compact design makes them suitable for everyday use, including studying, commuting, and entertainment. Enjoy a simple listening experience without tangled cables. A practical accessory for people who prefer convenience and flexibility in their daily routines.

### Improvement

The improved prompt defines the product, audience, tone, word count, and prohibited claims. This produces a focused product description while reducing unsupported marketing statements.

---

# Task 2: Rewrite "Answer this Customer"

## Objective

Rewrite a vague customer-service prompt to generate a professional response to a delayed-delivery complaint using policy context and a specific response structure.

### Before Prompt

```text
Answer this customer.
```

### Problems with the Before Prompt

- Does not explain the customer's problem.
- Does not provide delivery policy information.
- Does not specify the response tone.
- Does not define the response structure.
- May generate incorrect promises or unsupported information.

### After Prompt

```text
You are a professional retail customer support assistant.

Customer Complaint:
"My order was expected to arrive three days ago,
but I have still not received it. Please help me."

Policy Context:
1. Standard delivery takes 5-7 business days.
2. Delivery delays may occur due to logistics issues.
3. Customers can check their order status using
   their tracking number.
4. If the order is delayed beyond the promised
   delivery date, the support team can investigate.
5. Do not promise refunds or compensation unless
   the policy or an authorized agent confirms eligibility.

Instructions:
1. Acknowledge the customer's inconvenience.
2. Apologize politely for the delay.
3. Explain the delivery policy.
4. Suggest checking the tracking information.
5. Offer to investigate the order.
6. Do not invent a delivery date or tracking update.

Tone:
Empathetic, polite, and professional.

Expected Response Structure:
1. Greeting
2. Acknowledgement and apology
3. Policy explanation
4. Suggested next steps
5. Closing statement

Output:
Write a clear and helpful customer support response.
```

### Example Output

Dear Customer,

We sincerely apologize for the delay in receiving your order. We understand how inconvenient this situation can be.

Our standard delivery period is 5–7 business days. Occasionally, delays may occur due to logistics issues.

We recommend checking your order status using your tracking number. If your order has passed the promised delivery date, please share your order details so our support team can investigate the issue.

Thank you for your patience and understanding.

Best regards,  
Customer Support Team

### Improvement

The improved prompt provides the customer complaint, delivery policy, response tone, and expected structure. It also prevents the AI from making unsupported promises about refunds, compensation, or delivery dates.

---

# Task 3: Rewrite "Give Me Test Cases"

## Objective

Create a structured prompt for generating test cases for a coupon-validation function using supplied business rules and a required table format.

### Before Prompt

```text
Give me test cases for coupon validation.
```

### Problems with the Before Prompt

- Does not specify coupon-validation rules.
- Does not include valid and invalid scenarios.
- Does not mention boundary conditions.
- Does not define the expected test-case format.
- May generate irrelevant test cases.

### After Prompt

```text
You are a software testing engineer.

Create test cases for a coupon-validation function
using the following business rules.

Coupon Validation Rules:

1. Coupon codes must be valid and active.
2. Minimum order amount is ₹500.
3. Discount percentage must be between 1% and 50%.
4. Expired coupons must be rejected.
5. A coupon can be used only once per customer.
6. Invalid or empty coupon codes must be rejected.

Testing Requirements:

1. Include positive test cases.
2. Include negative test cases.
3. Include boundary-value test cases.
4. Test minimum order amount conditions.
5. Test expired coupon scenarios.
6. Test repeated coupon usage.
7. Test invalid discount percentages.

Expected Output Format:

| Test Case ID | Scenario | Input | Expected Result | Test Type |

Instructions:
- Use unique test case IDs.
- Cover all supplied business rules.
- Include realistic test data.
- Do not introduce additional business rules.
- Write clear and testable expected results.
```

### Example Output

| Test Case ID | Scenario | Input | Expected Result | Test Type |
|---|---|---|---|---|
| TC01 | Valid active coupon | SAVE10, Order ₹1000, Discount 10% | Coupon accepted | Positive |
| TC02 | Empty coupon code | Empty code | Coupon rejected | Negative |
| TC03 | Invalid coupon code | UNKNOWN | Coupon rejected | Negative |
| TC04 | Minimum order amount | SAVE10, Order ₹500 | Coupon accepted if other rules pass | Boundary |
| TC05 | Below minimum amount | SAVE10, Order ₹499 | Coupon rejected | Negative |
| TC06 | Expired coupon | Expired coupon code | Coupon rejected | Negative |
| TC07 | Maximum discount percentage | SAVE50, Discount 50% | Coupon accepted if other rules pass | Boundary |
| TC08 | Discount above maximum | SAVE60, Discount 60% | Coupon rejected | Negative |
| TC09 | Coupon already used | Previously redeemed code | Coupon rejected | Negative |
| TC10 | Minimum discount percentage | SAVE1, Discount 1% | Coupon accepted if other rules pass | Boundary |

### Improvement

The improved prompt provides clear business rules, testing requirements, and a fixed table format. It ensures that the generated test cases cover positive, negative, and boundary-value scenarios.

---

# Task 4: Create a Few-Shot Prompt for Feedback Classification

## Objective

Create a few-shot prompt with two examples to classify customer feedback into positive, neutral, or negative categories.

## What is Few-Shot Prompting?

Few-shot prompting is a prompt engineering technique in which the AI is given a small number of examples before performing a new task.

These examples help the AI understand the expected classification pattern and produce more consistent results.

### Before Prompt

```text
Classify the customer feedback.
```

### Problems with the Before Prompt

- Does not specify classification categories.
- Does not provide examples.
- Does not define the output format.
- May produce inconsistent classifications.

### After Prompt

```text
You are a customer feedback classification assistant.

Classify each customer feedback message into
one of the following categories:

1. Positive
2. Neutral
3. Negative

Examples:

Example 1:
Feedback: "The product quality is excellent.
I am very happy with my purchase."

Classification: Positive

Example 2:
Feedback: "The package arrived today.
The product is as described."

Classification: Neutral

Now classify the following feedback:

Feedback:
"The delivery was very late and the product
arrived damaged. I am disappointed."

Instructions:
1. Identify the overall sentiment.
2. Select only one classification.
3. Do not add unnecessary explanations.

Expected Output Format:

Feedback: [Customer feedback]
Classification: [Positive / Neutral / Negative]
```

### Example Output

```text
Feedback: The delivery was very late and the product
arrived damaged. I am disappointed.

Classification: Negative
```

### Improvement

The improved prompt provides two examples showing how customer feedback should be classified. It defines the three categories and specifies the expected output format.

This helps the AI understand the task and produce more consistent classifications.

---

# Task 5: Iteratively Refine One Prompt in Three Steps

## Objective

Improve a prompt through three refinement stages to demonstrate how additional instructions increase output quality.

### Selected Prompt: Customer Feedback Classification

## Step 1: Basic Prompt

### Prompt

```text
Classify this customer feedback.
```

### Problems

- No classification categories.
- No output format.
- No instructions about sentiment.
- May produce different types of responses.

### Example Output

```text
The customer seems unhappy with the product
and may have experienced a bad shopping experience.
```

### Improvement

The prompt needs clearly defined classification categories and a specific task.

---

## Step 2: Add Categories and Instructions

### Prompt

```text
Classify the following customer feedback
as Positive, Neutral, or Negative.

Feedback:
"The delivery was late and I am unhappy."

Select only one category.
```

### Example Output

```text
Classification: Negative
```

### Improvement

Adding classification categories and instructions makes the task more specific. The AI now provides a clear sentiment label instead of a general explanation.

---

## Step 3: Add Examples and Output Format

### Prompt

```text
You are a customer feedback classification assistant.

Classify feedback into:
Positive, Neutral, or Negative.

Examples:

Feedback: "Excellent service and fast delivery."
Classification: Positive

Feedback: "My order arrived today."
Classification: Neutral

Now classify:

Feedback:
"The delivery was late and I am unhappy."

Instructions:
1. Identify the overall sentiment.
2. Select only one category.
3. Follow the specified output format.
4. Do not include additional explanations.

Output Format:
Classification: [Category]
```

### Example Output

```text
Classification: Negative
```

### Improvement

Adding examples demonstrates the expected classification pattern. A fixed output format improves consistency and makes the result easier to process automatically.

## Comparison of Three Refinement Steps

| Step | Prompt Improvement | Result |
|---|---|---|
| Step 1 | Basic instruction | Unstructured response |
| Step 2 | Added categories and instructions | Clear classification |
| Step 3 | Added examples and output format | More consistent classification |

## Justification

Prompt refinement improves the quality of AI-generated results by gradually adding:

1. Clear task instructions.
2. Specific constraints and categories.
3. Examples of expected behaviour.
4. A structured output format.

This reduces ambiguity and improves consistency across repeated tasks.

---

# Overall Before and After Prompt Comparison

| Task | Before Prompt | After Prompt | Main Improvement |
|---|---|---|---|
| Product Description | Describe this product | Specifies product, audience, tone, 50 words, and prohibited claims | More accurate and targeted descriptions |
| Customer Response | Answer this customer | Includes complaint, policy context, tone, and response structure | More empathetic and policy-compliant responses |
| Test Cases | Give me test cases | Includes business rules, testing scenarios, and table format | Better test coverage and structured results |
| Feedback Classification | Classify the customer feedback | Includes two examples, categories, and output format | More consistent classification |
| Prompt Refinement | Basic classification prompt | Progressively adds categories, examples, and constraints | Improved clarity and repeatability |

---

# Best Practices for Prompt Engineering

1. **Be Specific:** Clearly explain what the AI needs to do.
2. **Provide Context:** Include relevant product, customer, or business information.
3. **Define the Audience:** Specify who the generated content is intended for.
4. **Set the Tone:** Mention whether the response should be professional, friendly, formal, or empathetic.
5. **Add Constraints:** Specify word limits and prohibited claims.
6. **Use Examples:** Provide sample inputs and expected outputs when needed.
7. **Define Output Format:** Use tables, lists, or structured responses.
8. **Refine Iteratively:** Improve prompts by testing outputs and adding missing instructions.
9. **Verify Results:** Check generated information against actual policies and business rules.

---

# Conclusion

Prompt engineering helps retail support teams generate accurate, consistent, and useful AI responses.

By transforming vague prompts into structured instructions, the team can improve product descriptions, customer support responses, software test cases, and feedback classification.

Few-shot prompting provides examples that guide AI behaviour, while iterative refinement improves prompt quality through multiple stages.

These techniques make GenAI outputs more reliable and repeatable for retail business operations.