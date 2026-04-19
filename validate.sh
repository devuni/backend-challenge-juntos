#!/bin/bash

API_URL="http://localhost:8080/api/v1/users?pageNumber=1&pageSize=10"

response=$(curl -s --location "$API_URL")

if echo "$response" | grep -q '"pageNumber"' && \
   echo "$response" | grep -q '"pageSize"' && \
   echo "$response" | grep -q '"totalCount"' && \
   echo "$response" | grep -q '2000' && \
   echo "$response" | grep -q '"users"'; then
  echo "Response body is valid."
else
  echo "Response body is invalid."
fi